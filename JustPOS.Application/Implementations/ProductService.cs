using JustPOS.Application.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Product;
using JustPOS.Application.DTOs.Response;
using JustPOS.Application.Exceptions;
using JustPOS.Application.Validators.Product;
using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;
using JustPOS.Domain.RepositoryInterface;
using Microsoft.Extensions.Logging;
using static JustPOS.Application.Constants.ErrorConstants;

namespace JustPOS.Application.Implementations
{
    public class ProductService(
        IProductRepository products,
        ICategoryRepository categories,
        IStockRepository stocks,
        IDiscountRepository discounts,
        ILogger<ProductService> logger) : IProductService
    {
        public async Task<Result> AddProductAsync(AddProductRequestDto request, string createdBy)
        {
            var validationError = ProductRequestValidator.AddProductValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Products.InvalidInput(validationError));
            }

            if (await products.ProductExistsAsync(request.Code))
            {
                return Result.Failure(Products.CodeExists);
            }

            var category = await categories.GetByNameAsync(request.Category);
            if (category is null || !category.IsActive)
            {
                return Result.Failure(Products.CategoryNotFound);
            }

            var type = Enum.Parse<ProductType>(request.Type);

            if (type == ProductType.NON_INVENTORY && request.SellingPrice is null)
            {
                return Result.Failure(Products.SellingPriceRequired);
            }

            var product = new ProductDomain
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Code = request.Code,
                Type = type,
                MinStock = type == ProductType.INVENTORY ? request.MinStock ?? 0 : 0,
                SellingPrice = type == ProductType.NON_INVENTORY ? request.SellingPrice : null,
                CostPrice = type == ProductType.NON_INVENTORY ? request.CostPrice : 0,
                ImageUrl = request.ImageUrl,
                ImagePublicId = request.ImagePublicId,
                IsActive = true,
                CategoryId = category.Id,
            };

            try
            {
                await products.AddAsync(product);
                await products.CommitAsync();
            }
            catch (DuplicateRecordException)
            {
                return Result.Failure(Products.Duplicate);
            }

            logger.LogInformation(
                "Product {ProductId} ({ProductCode}, {ProductType}) created in category {CategoryId} by {ActorId}",
                product.Id, product.Code, product.Type, product.CategoryId, createdBy);

            return Result.Success();
        }

        public async Task<Result> EditProductAsync(EditProductRequestDto request, string updatedBy)
        {
            // 1. Validate every input before any database query
            var validationError = ProductRequestValidator.EditProductValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Products.InvalidInput(validationError));
            }

            var product = await products.GetByIdAsync(request.ProductId);
            if (product is null)
            {
                return Result.Failure(Products.NotFound);
            }

            // 2. A field that was not sent keeps its value
            var code = request.Code ?? product.Code;

            // A new code must be unused
            if (code != product.Code && await products.ProductExistsAsync(code))
            {
                return Result.Failure(Products.CodeExists);
            }

            var type = request.Type is null ? product.Type : Enum.Parse<ProductType>(request.Type);

            // A product that still has stock cannot become a made-to-order product
            if (type == ProductType.NON_INVENTORY
                && product.Type == ProductType.INVENTORY
                && product.QuantityInStock > 0)
            {
                return Result.Failure(Products.HasStock);
            }

            var categoryId = product.CategoryId;
            if (request.Category is not null)
            {
                var category = await categories.GetByNameAsync(request.Category);

                // The product's current category may stay even if it was deactivated later
                if (category is null || (!category.IsActive && category.Id != product.CategoryId))
                {
                    return Result.Failure(Products.CategoryNotFound);
                }

                categoryId = category.Id;
            }

            var sellingPrice = request.SellingPrice ?? product.SellingPrice;
            if (type == ProductType.NON_INVENTORY && sellingPrice is null)
            {
                return Result.Failure(Products.SellingPriceRequired);
            }

            // 3. The type decides which fields apply, the same as when adding a product
            var updated = new ProductDomain
            {
                Id = product.Id,
                Code = code,
                QuantityInStock = product.QuantityInStock,
                IsActive = product.IsActive,
                Name = request.Name ?? product.Name,
                CategoryId = categoryId,
                Type = type,
                MinStock = type == ProductType.INVENTORY ? request.MinStock ?? product.MinStock : 0,
                SellingPrice = type == ProductType.NON_INVENTORY ? sellingPrice : null,
                CostPrice = type == ProductType.NON_INVENTORY ? request.CostPrice ?? product.CostPrice : 0,
                // An empty value clears the image
                ImageUrl = request.ImageUrl is null ? product.ImageUrl : NullIfEmpty(request.ImageUrl),
                ImagePublicId = request.ImagePublicId is null ? product.ImagePublicId : NullIfEmpty(request.ImagePublicId)
            };

            var changedFields = GetChangedFields(product, updated);
            if (changedFields.Count == 0)
            {
                return Result.Success();
            }

            // A discount was made for this type and price
            var typeChanged = updated.Type != product.Type;
            if (typeChanged || updated.SellingPrice != product.SellingPrice)
            {
                var productDiscounts = await discounts.GetUnexpiredByProductAsync(product.Id);

                if (typeChanged && productDiscounts.Count > 0)
                {
                    return Result.Failure(Products.HasDiscounts);
                }

                if (updated.SellingPrice is decimal newPrice
                    && productDiscounts.Any(discount => discount.StockItemId is null && discount.IsTooLargeFor(newPrice)))
                {
                    return Result.Failure(Products.PriceBelowDiscount);
                }
            }

            // 4. Save. The stock and status are never changed here
            try
            {
                if (!await products.UpdateAsync(product.Id, updated))
                {
                    return Result.Failure(Products.NotFound);
                }

                await products.CommitAsync();
            }
            catch (DuplicateRecordException)
            {
                return Result.Failure(Products.Duplicate);
            }

            // Only the field names are logged, never the values
            logger.LogInformation(
                "Product {ProductId} updated by {ActorId}. Changed: {ChangedFields}",
                product.Id, updatedBy, string.Join(", ", changedFields));

            return Result.Success();
        }

        private static string? NullIfEmpty(string value) => value.Length == 0 ? null : value;

        private static List<string> GetChangedFields(ProductDomain before, ProductDomain after)
        {
            var changed = new List<string>();

            if (before.Name != after.Name) changed.Add(nameof(after.Name));
            if (before.Code != after.Code) changed.Add(nameof(after.Code));
            if (before.CategoryId != after.CategoryId) changed.Add("Category");
            if (before.Type != after.Type) changed.Add(nameof(after.Type));
            if (before.MinStock != after.MinStock) changed.Add(nameof(after.MinStock));
            if (before.SellingPrice != after.SellingPrice) changed.Add(nameof(after.SellingPrice));
            if (before.CostPrice != after.CostPrice) changed.Add(nameof(after.CostPrice));
            if (before.ImageUrl != after.ImageUrl) changed.Add(nameof(after.ImageUrl));
            if (before.ImagePublicId != after.ImagePublicId) changed.Add(nameof(after.ImagePublicId));

            return changed;
        }

        public async Task<Result> UpdateProductStatusAsync(UpdateProductStatusRequestDto request, string updatedBy)
        {
            // 1. Validate every input before any database query
            var validationError = ProductRequestValidator.UpdateProductStatusValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Products.InvalidInput(validationError));
            }

            var isActive = request.IsActive!.Value;

            if (!await products.UpdateIsActiveStatusAsync(request.Code, isActive))
            {
                return Result.Failure(Products.NotFound);
            }

            await products.CommitAsync();

            logger.LogInformation(
                "Product {ProductCode} status updated to {IsActive} by {ActorId}",
                request.Code, isActive, updatedBy);

            return Result.Success();
        }

        public async Task<Result<IReadOnlyList<ProductResponseDto>>> GetAllAsync()
        {
            var allProducts = await products.GetAllAsync();

            IReadOnlyList<ProductResponseDto> response = allProducts
                .OrderBy(product => product.Name)
                .Select(product => new ProductResponseDto(
                    product.Id,
                    product.Name,
                    product.Code,
                    product.CategoryName!,
                    product.Type.ToString(),
                    product.QuantityInStock,
                    product.MinStock,
                    product.SellingPrice,
                    product.CostPrice,
                    product.ImageUrl,
                    product.ImagePublicId,
                    product.IsActive))
                .ToList();

            return Result.Success(response);
        }

        public async Task<Result<IReadOnlyList<CashierProductResponseDto>>> GetAllForCashierAsync()
        {
            var activeDiscounts = await discounts.GetActiveAsync(DateTime.UtcNow);

            // Inventory discounts belong to a stock item, the others to a product.
            // Date ranges cannot overlap, so there is one active discount for each at most
            var itemDiscounts = activeDiscounts
                .Where(discount => discount.StockItemId is not null)
                .ToDictionary(discount => discount.StockItemId!.Value);
            var productDiscounts = activeDiscounts
                .Where(discount => discount.StockItemId is null)
                .ToDictionary(discount => discount.ProductId);

            var items = await stocks.GetSellableItemsAsync();
            var productCodes = items.Select(item => item.ProductCode!).Distinct().ToList();
            var inventory = (await products.GetByCodesAsync(productCodes))
                .ToDictionary(product => product.Id);

            // A stock item with a discount is split: the discounted units, then the rest at full price
            var portions = items.SelectMany(item =>
            {
                var discount = itemDiscounts.GetValueOrDefault(item.Id);
                var discounted = Math.Min(item.QuantityRemaining, discount?.RemainingQuantity ?? 0);

                return new[]
                {
                    (Item: item, Discount: discount, Quantity: discounted),
                    (Item: item, Discount: (DiscountDomain?)null, Quantity: item.QuantityRemaining - discounted)
                };
            })
            .Where(portion => portion.Quantity > 0);

            // One line for each price and discount of a product
            var inventoryLines = portions
                .GroupBy(portion => (portion.Item.ProductId, portion.Item.SellingPrice, portion.Discount))
                .Select(group => ToCashierLine(
                    inventory[group.Key.ProductId],
                    group.Key.SellingPrice,
                    group.Key.Discount,
                    group.Select(portion => new CashierStockItemDto(portion.Item.Id, portion.Quantity)).ToList(),
                    quantityAvailable: group.Sum(portion => portion.Quantity),
                    minStock: inventory[group.Key.ProductId].MinStock));

            // Made to order products have no stock, so only a discounted line has a quantity limit.
            // With a discount they are listed twice: discounted and at full price
            var nonInventoryLines = (await products.GetActiveNonInventoryAsync())
                .SelectMany(product =>
                {
                    var price = product.SellingPrice!.Value;
                    var fullPrice = ToCashierLine(product, price, null, [], quantityAvailable: null, minStock: 0);

                    return productDiscounts.TryGetValue(product.Id, out var discount)
                        ? new[] { ToCashierLine(product, price, discount, [], discount.RemainingQuantity, minStock: 0), fullPrice }
                        : [fullPrice];
                });

            IReadOnlyList<CashierProductResponseDto> response = inventoryLines
                .Concat(nonInventoryLines)
                .OrderBy(line => line.Name)
                .ThenBy(line => line.SellingPrice)
                .ToList();

            return Result.Success(response);
        }

        private static CashierProductResponseDto ToCashierLine(
            ProductDomain product,
            decimal price,
            DiscountDomain? discount,
            IReadOnlyList<CashierStockItemDto> stockItems,
            int? quantityAvailable,
            int minStock) => new(
                product.Id,
                product.Name,
                product.Code,
                product.CategoryName!,
                product.ImageUrl,
                product.Type.ToString(),
                SellingPrice: discount?.ApplyTo(price) ?? price,
                OriginalPrice: price,
                DiscountId: discount?.Code,
                Discount: discount is null
                    ? null
                    : new CashierDiscountDto(discount.Code, discount.Type.ToString().ToLowerInvariant(), discount.Value),
                stockItems,
                quantityAvailable,
                minStock);
    }
}
