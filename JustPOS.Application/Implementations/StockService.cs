using JustPOS.Application.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Stock;
using JustPOS.Application.DTOs.Response;
using JustPOS.Application.Exceptions;
using JustPOS.Application.Validators.Stock;
using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;
using JustPOS.Domain.RepositoryInterface;
using Microsoft.Extensions.Logging;
using static JustPOS.Application.Constants.ErrorConstants;

namespace JustPOS.Application.Implementations
{
    public class StockService(
        IStockRepository stocks,
        ISupplierRepository suppliers,
        IProductRepository products,
        IUserRepository users,
        IDiscountRepository discounts,
        ILogger<StockService> logger) : IStockService
    {
        public async Task<Result> AddStockAsync(AddStockRequestDto request, string createdBy)
        {
            // 1. Validate every input before any database query
            var validationError = StockRequestValidator.AddStockValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Stocks.InvalidInput(validationError));
            }

            if (await stocks.CodeExistsAsync(request.Code))
            {
                return Result.Failure(Stocks.CodeExists);
            }

            var supplier = await suppliers.GetByCodeAsync(request.SupplierCode);
            if (supplier is null || !supplier.IsActive)
            {
                return Result.Failure(Stocks.SupplierNotFound);
            }

            // 2. Every line must be an existing inventory product
            var items = request.Items!;
            var productCodes = items.Select(item => item.ProductCode).Distinct().ToList();
            var productsByCode = (await products.GetByCodesAsync(productCodes))
                .ToDictionary(product => product.Code);

            foreach (var code in productCodes)
            {
                if (!productsByCode.TryGetValue(code, out var product))
                {
                    return Result.Failure(Stocks.ProductNotFound(code));
                }

                if (product.Type != ProductType.INVENTORY)
                {
                    return Result.Failure(Stocks.NotInventoryProduct(code));
                }
            }

            var stockId = Guid.NewGuid();
            var stock = new StockDomain
            {
                Id = stockId,
                Code = request.Code,
                SupplierId = supplier.Id,
                TotalPrice = request.TotalPrice!.Value,
                ReceivedDate = request.ReceivedDate!.Value,
                InvoiceNumber = NullIfBlank(request.InvoiceNumber),
                Notes = NullIfBlank(request.Notes),
                Items = items.Select(item => new StockItemDomain
                {
                    Id = Guid.NewGuid(),
                    StockId = stockId,
                    ProductId = productsByCode[item.ProductCode].Id,
                    QuantityReceived = item.QuantityReceived!.Value,
                    // Nothing has been sold from a new batch
                    QuantityRemaining = item.QuantityReceived!.Value,
                    UnitCost = item.UnitCost!.Value,
                    SellingPrice = item.SellingPrice!.Value
                }).ToList()
            };

            // 3. The receipt, its items and the product quantities are saved together
            try
            {
                await stocks.AddReceiptAsync(stock, createdBy);
            }
            catch (DuplicateRecordException)
            {
                return Result.Failure(Stocks.Duplicate);
            }

            logger.LogInformation(
                "Stock {StockId} ({StockCode}) received from supplier {SupplierId} with {ItemCount} items, {TotalQuantity} units, by {ActorId}",
                stock.Id, stock.Code, supplier.Id, stock.Items.Count,
                stock.Items.Sum(item => item.QuantityReceived), createdBy);

            return Result.Success();
        }

        public async Task<Result> EditStockAsync(EditStockRequestDto request, string updatedBy)
        {
            // 1. Validate every input before any database query
            var validationError = StockRequestValidator.EditStockValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Stocks.InvalidInput(validationError));
            }

            var stock = await stocks.GetByCodeAsync(request.Code);
            if (stock is null)
            {
                return Result.Failure(Stocks.NotFound);
            }

            // The receipt may keep its supplier even if it was deactivated later
            var supplier = await suppliers.GetByCodeAsync(request.SupplierCode);
            if (supplier is null || (!supplier.IsActive && supplier.Id != stock.SupplierId))
            {
                return Result.Failure(Stocks.SupplierNotFound);
            }

            var productCodes = request.Items!.Select(item => item.ProductCode).Distinct().ToList();
            var productsByCode = (await products.GetByCodesAsync(productCodes))
                .ToDictionary(product => product.Code);

            // 2. Work out which lines are new, changed or removed
            var notListed = stock.Items.ToDictionary(item => item.Id);
            var added = new List<StockItemDomain>();
            var updated = new List<StockItemChange>();

            foreach (var item in request.Items!)
            {
                if (!productsByCode.TryGetValue(item.ProductCode, out var product))
                {
                    return Result.Failure(Stocks.ProductNotFound(item.ProductCode));
                }

                StockItemDomain? before = null;
                if (item.StockItemId is not null && !notListed.Remove(item.StockItemId.Value, out before))
                {
                    return Result.Failure(Stocks.ItemNotFound);
                }

                var isNewProduct = before is null || before.ProductId != product.Id;
                if (isNewProduct && product.Type != ProductType.INVENTORY)
                {
                    return Result.Failure(Stocks.NotInventoryProduct(product.Code));
                }

                // What was already sold from this line stays sold
                var sold = before is null ? 0 : before.QuantityReceived - before.QuantityRemaining;
                if (sold > 0 && isNewProduct)
                {
                    return Result.Failure(Stocks.SoldItemProductChanged);
                }

                if (item.QuantityReceived!.Value < sold)
                {
                    return Result.Failure(Stocks.QuantityBelowSold(product.Code, sold));
                }

                var after = new StockItemDomain
                {
                    Id = before?.Id ?? Guid.NewGuid(),
                    StockId = stock.Id,
                    ProductId = product.Id,
                    QuantityReceived = item.QuantityReceived.Value,
                    QuantityRemaining = item.QuantityReceived.Value - sold,
                    UnitCost = item.UnitCost!.Value,
                    SellingPrice = item.SellingPrice!.Value
                };

                if (before is null)
                {
                    added.Add(after);
                }
                else if (before.ProductId != after.ProductId
                    || before.QuantityReceived != after.QuantityReceived
                    || before.UnitCost != after.UnitCost
                    || before.SellingPrice != after.SellingPrice)
                {
                    updated.Add(new StockItemChange(before, after));
                }
            }

            var removed = notListed.Values.ToList();
            if (removed.Any(item => item.QuantityRemaining < item.QuantityReceived))
            {
                return Result.Failure(Stocks.SoldItemRemoved);
            }

            // A discount points at its stock item and product
            var removedOrSwapped = removed.Select(item => item.Id)
                .Concat(updated.Where(change => change.Before.ProductId != change.After.ProductId)
                    .Select(change => change.Before.Id))
                .ToList();

            if (removedOrSwapped.Count > 0 && await discounts.AnyForStockItemsAsync(removedOrSwapped))
            {
                return Result.Failure(Stocks.ItemHasDiscount);
            }

            // A lower price must stay above the item's fixed discounts
            foreach (var change in updated.Where(change => change.After.SellingPrice < change.Before.SellingPrice))
            {
                var productDiscounts = await discounts.GetUnexpiredByProductAsync(change.After.ProductId);

                if (productDiscounts.Any(discount => discount.StockItemId == change.Before.Id
                    && discount.IsTooLargeFor(change.After.SellingPrice)))
                {
                    return Result.Failure(Stocks.PriceBelowDiscount);
                }
            }

            var invoiceNumber = NullIfBlank(request.InvoiceNumber);
            var notes = NullIfBlank(request.Notes);

            var headerUnchanged = stock.SupplierId == supplier.Id
                && stock.TotalPrice == request.TotalPrice!.Value
                && stock.ReceivedDate == request.ReceivedDate!.Value
                && stock.InvoiceNumber == invoiceNumber
                && stock.Notes == notes;

            if (headerUnchanged && added.Count == 0 && updated.Count == 0 && removed.Count == 0)
            {
                return Result.Success();
            }

            stock.SupplierId = supplier.Id;
            stock.TotalPrice = request.TotalPrice!.Value;
            stock.ReceivedDate = request.ReceivedDate!.Value;
            stock.InvoiceNumber = invoiceNumber;
            stock.Notes = notes;

            // 3. The receipt, its items and the product quantities are saved together
            var changes = new StockItemChanges(added, updated, removed);
            if (!await stocks.UpdateReceiptAsync(stock, changes, updatedBy))
            {
                return Result.Failure(Stocks.ChangedMeanwhile);
            }

            logger.LogInformation(
                "Stock {StockId} ({StockCode}) edited by {ActorId}. Items added: {Added}, changed: {Updated}, removed: {Removed}",
                stock.Id, stock.Code, updatedBy, added.Count, updated.Count, removed.Count);

            return Result.Success();
        }

        public async Task<Result<IReadOnlyList<StockResponseDto>>> GetAllAsync()
        {
            var allStocks = await stocks.GetAllAsync();

            // CreatedBy holds the user's id, the screen shows the username
            var usernames = (await users.GetAllAsync())
                .ToDictionary(user => user.Id.ToString(), user => user.Username, StringComparer.OrdinalIgnoreCase);

            IReadOnlyList<StockResponseDto> response = allStocks
                .OrderByDescending(stock => stock.ReceivedDate)
                .ThenByDescending(stock => stock.CreatedAt)
                .Select(stock => new StockResponseDto(
                    stock.Id,
                    stock.Code,
                    stock.SupplierCode!,
                    stock.SupplierName!,
                    stock.TotalPrice,
                    stock.ReceivedDate,
                    stock.InvoiceNumber,
                    stock.Notes,
                    usernames.GetValueOrDefault(stock.CreatedBy ?? string.Empty),
                    AsUtc(stock.CreatedAt),
                    stock.Items.OrderBy(item => item.ProductName).Select(ToItemResponse).ToList()))
                .ToList();

            return Result.Success(response);
        }

        public async Task<Result<IReadOnlyList<StockItemResponseDto>>> GetByProductAsync(GetStockByProductRequestDto request)
        {
            var validationError = StockRequestValidator.GetByProductValidation(request);
            if (validationError is not null)
            {
                return Result.Failure<IReadOnlyList<StockItemResponseDto>>(Stocks.InvalidInput(validationError));
            }

            var product = (await products.GetByCodesAsync([request.ProductCode])).FirstOrDefault();
            if (product is null)
            {
                return Result.Failure<IReadOnlyList<StockItemResponseDto>>(Stocks.ProductNotFound(request.ProductCode));
            }

            var items = await stocks.GetItemsByProductAsync(product.Id);

            IReadOnlyList<StockItemResponseDto> response = items.Select(ToItemResponse).ToList();

            return Result.Success(response);
        }

        private static StockItemResponseDto ToItemResponse(StockItemDomain item) => new(
            item.Id,
            item.StockCode!,
            item.ProductId,
            item.ProductCode!,
            item.ProductName!,
            item.QuantityReceived,
            item.QuantityRemaining,
            item.UnitCost,
            item.SellingPrice,
            item.UnitCost * item.QuantityReceived,
            AsUtc(item.CreatedAt));

        // The database stores UTC but returns it unmarked, so browsers would read it as local time
        private static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);

        private static string? NullIfBlank(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}