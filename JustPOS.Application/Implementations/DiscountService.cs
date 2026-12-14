using JustPOS.Application.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Discount;
using JustPOS.Application.DTOs.Response;
using JustPOS.Application.Validators.Discount;
using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;
using JustPOS.Domain.RepositoryInterface;
using Microsoft.Extensions.Logging;
using static JustPOS.Application.Constants.ErrorConstants;

namespace JustPOS.Application.Implementations
{
    public class DiscountService(
        IDiscountRepository discounts,
        IProductRepository products,
        IStockRepository stocks,
        ILogger<DiscountService> logger) : IDiscountService
    {
        public async Task<Result> AddDiscountAsync(AddDiscountRequestDto request, string createdBy)
        {
            // 1. Validate every input before any database query
            var validationError = DiscountRequestValidator.AddDiscountValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Discounts.InvalidInput(validationError));
            }

            var product = (await products.GetByCodesAsync([request.ProductCode])).FirstOrDefault();
            if (product is null)
            {
                return Result.Failure(Discounts.ProductNotFound);
            }

            var type = Enum.Parse<DiscountType>(request.DiscountType, ignoreCase: true);
            var quantity = request.Quantity!.Value;

            // 2. An inventory discount belongs to one stock item, other discounts to the product
            decimal price;
            Guid? stockItemId = null;

            if (product.Type == ProductType.INVENTORY)
            {
                if (request.StockItemId is null)
                {
                    return Result.Failure(Discounts.StockItemRequired);
                }

                // Looked up among this product's items, so another product's item is not accepted
                var item = (await stocks.GetItemsByProductAsync(product.Id))
                    .FirstOrDefault(x => x.Id == request.StockItemId);
                if (item is null)
                {
                    return Result.Failure(Discounts.StockItemNotFound);
                }

                if (quantity > item.QuantityRemaining)
                {
                    return Result.Failure(Discounts.QuantityExceedsStock(item.QuantityRemaining));
                }

                price = item.SellingPrice;
                stockItemId = item.Id;
            }
            else
            {
                price = product.SellingPrice!.Value;
            }

            if (type == DiscountType.Fixed && request.DiscountValue >= price)
            {
                return Result.Failure(Discounts.ValueNotBelowPrice(price));
            }

            var discount = new DiscountDomain
            {
                Id = Guid.NewGuid(),
                ProductId = product.Id,
                StockItemId = stockItemId,
                Type = type,
                Value = request.DiscountValue!.Value,
                Quantity = quantity,
                RemainingQuantity = quantity,
                StartDate = DiscountRequestValidator.ToUtc(request.StartDate!.Value),
                EndDate = DiscountRequestValidator.ToUtc(request.EndDate!.Value),
                IsActive = true
            };

            // 3. The code is generated while saving
            var code = await discounts.AddIfNoOverlapAsync(discount);
            if (code is null)
            {
                return Result.Failure(Discounts.Overlapping);
            }

            logger.LogInformation(
                "Discount {DiscountId} ({DiscountCode}) created for product {ProductId}, stock item {StockItemId} by {ActorId}",
                discount.Id, code, product.Id, stockItemId, createdBy);

            return Result.Success();
        }

        public async Task<Result> EditDiscountAsync(EditDiscountRequestDto request, string updatedBy)
        {
            // 1. Validate what was sent before any database query
            var validationError = DiscountRequestValidator.EditDiscountValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Discounts.InvalidInput(validationError));
            }

            var discount = await discounts.GetByCodeAsync(request.Code);
            if (discount is null)
            {
                return Result.Failure(Discounts.NotFound);
            }

            if (discount.GetStatus(DateTime.UtcNow) == DiscountStatus.Expired)
            {
                return Result.Failure(Discounts.Expired);
            }

            // 2. A field that was not sent keeps its value. The merged terms must be valid
            var typeName = request.DiscountType ?? discount.Type.ToString();
            var value = request.DiscountValue ?? discount.Value;
            var quantity = request.Quantity ?? discount.Quantity;
            var startDate = DiscountRequestValidator.ToUtc(request.StartDate ?? discount.StartDate);
            var endDate = DiscountRequestValidator.ToUtc(request.EndDate ?? discount.EndDate);

            var termsError = DiscountRequestValidator.TermsValidation(typeName, value, quantity, startDate, endDate);
            if (termsError is not null)
            {
                return Result.Failure(Discounts.InvalidInput(termsError));
            }

            var type = Enum.Parse<DiscountType>(typeName, ignoreCase: true);

            var changedFields = new List<string>();
            if (type != discount.Type) changedFields.Add(nameof(discount.Type));
            if (value != discount.Value) changedFields.Add(nameof(discount.Value));
            if (quantity != discount.Quantity) changedFields.Add(nameof(discount.Quantity));
            if (startDate != discount.StartDate) changedFields.Add(nameof(discount.StartDate));
            if (endDate != discount.EndDate) changedFields.Add(nameof(discount.EndDate));

            if (changedFields.Count == 0)
            {
                return Result.Success();
            }

            // What was already sold with this discount stays sold
            var sold = discount.Quantity - discount.RemainingQuantity;
            if (quantity < sold)
            {
                return Result.Failure(Discounts.QuantityBelowSold(sold));
            }

            // 3. The price and the stock are checked only when the terms that depend on them change,
            // so an end date can still be moved after the stock has been sold down
            var priceTermsChanged = type != discount.Type || value != discount.Value;
            if (priceTermsChanged || quantity != discount.Quantity)
            {
                decimal price;

                if (discount.StockItemId is not null)
                {
                    var item = (await stocks.GetItemsByProductAsync(discount.ProductId))
                        .First(x => x.Id == discount.StockItemId);

                    if (quantity > discount.Quantity && quantity - sold > item.QuantityRemaining)
                    {
                        return Result.Failure(Discounts.QuantityExceedsStock(item.QuantityRemaining));
                    }

                    price = item.SellingPrice;
                }
                else
                {
                    price = (await products.GetByIdAsync(discount.ProductId))!.SellingPrice ?? 0;
                }

                if (priceTermsChanged && type == DiscountType.Fixed && value >= price)
                {
                    return Result.Failure(Discounts.ValueNotBelowPrice(price));
                }
            }

            var after = new DiscountDomain
            {
                Id = discount.Id,
                ProductId = discount.ProductId,
                StockItemId = discount.StockItemId,
                IsActive = discount.IsActive,
                Type = type,
                Value = value,
                Quantity = quantity,
                RemainingQuantity = quantity - sold,
                StartDate = startDate,
                EndDate = endDate
            };

            switch (await discounts.UpdateIfNoOverlapAsync(discount, after, updatedBy))
            {
                case DiscountSaveResult.Overlapping:
                    return Result.Failure(Discounts.Overlapping);
                case DiscountSaveResult.ChangedMeanwhile:
                    return Result.Failure(Discounts.ChangedMeanwhile);
            }

            logger.LogInformation(
                "Discount {DiscountId} ({DiscountCode}) updated by {ActorId}. Changed: {ChangedFields}",
                discount.Id, discount.Code, updatedBy, string.Join(", ", changedFields));

            return Result.Success();
        }

        public async Task<Result> UpdateDiscountStatusAsync(UpdateDiscountStatusRequestDto request, string updatedBy)
        {
            var validationError = DiscountRequestValidator.UpdateDiscountStatusValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Discounts.InvalidInput(validationError));
            }

            var discount = await discounts.GetByCodeAsync(request.Code);
            if (discount is null)
            {
                return Result.Failure(Discounts.NotFound);
            }

            if (discount.GetStatus(DateTime.UtcNow) == DiscountStatus.Expired)
            {
                return Result.Failure(Discounts.ExpiredStatus);
            }

            var isActive = request.IsActive!.Value;
            if (discount.IsActive == isActive)
            {
                return Result.Success();
            }

            if (!await discounts.UpdateIsActiveStatusAsync(discount.Id, isActive))
            {
                return Result.Failure(Discounts.Overlapping);
            }

            logger.LogInformation(
                "Discount {DiscountId} ({DiscountCode}) status updated to {IsActive} by {ActorId}",
                discount.Id, discount.Code, isActive, updatedBy);

            return Result.Success();
        }

        public async Task<Result<IReadOnlyList<DiscountResponseDto>>> GetAllAsync(GetDiscountsRequestDto request)
        {
            var validationError = DiscountRequestValidator.GetDiscountsValidation(request);
            if (validationError is not null)
            {
                return Result.Failure<IReadOnlyList<DiscountResponseDto>>(Discounts.InvalidInput(validationError));
            }

            // One time for the whole list, so every status is worked out the same way
            var now = DateTime.UtcNow;
            var allDiscounts = await discounts.GetAllAsync();

            IReadOnlyList<DiscountResponseDto> response = allDiscounts
                .Where(discount => request.ProductCode is null || discount.ProductCode == request.ProductCode)
                .Where(discount => request.StockItemId is null || discount.StockItemId == request.StockItemId)
                .Where(discount => request.Status is null
                    || string.Equals(discount.GetStatus(now).ToString(), request.Status, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(discount => discount.CreatedAt)
                .Select(discount => ToResponse(discount, now))
                .ToList();

            return Result.Success(response);
        }

        private static DiscountResponseDto ToResponse(DiscountDomain discount, DateTime now) => new(
            discount.Id,
            discount.Code,
            discount.ProductId,
            discount.ProductCode!,
            discount.ProductName!,
            discount.ProductType.ToString(),
            discount.StockItemId,
            discount.StockItemStockCode,
            discount.Type.ToString().ToLowerInvariant(),
            discount.Value,
            discount.Quantity,
            discount.RemainingQuantity,
            DiscountRequestValidator.ToUtc(discount.StartDate),
            DiscountRequestValidator.ToUtc(discount.EndDate),
            discount.IsActive,
            discount.GetStatus(now).ToString().ToLowerInvariant(),
            DiscountRequestValidator.ToUtc(discount.CreatedAt));

        public async Task<Result<DiscountResponseDto>> GetByCodeAsync(GetDiscountRequestDto request)
        {
            var validationError = DiscountRequestValidator.GetDiscountValidation(request);
            if (validationError is not null)
            {
                return Result.Failure<DiscountResponseDto>(Discounts.InvalidInput(validationError));
            }

            var discount = await discounts.GetByCodeAsync(request.Code);
            if (discount is null)
            {
                return Result.Failure<DiscountResponseDto>(Discounts.NotFound);
            }

            return Result.Success(ToResponse(discount, DateTime.UtcNow));
        }

        public async Task<Result> DeleteDiscountAsync(DeleteDiscountRequestDto request, string deletedBy)
        {
            var validationError = DiscountRequestValidator.DeleteDiscountValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Discounts.InvalidInput(validationError));
            }

            var discount = await discounts.GetByCodeAsync(request.Code);
            if (discount is null)
            {
                return Result.Failure(Discounts.NotFound);
            }

            // Past sales refer to the discount, so a used one is kept
            if (discount.RemainingQuantity < discount.Quantity)
            {
                return Result.Failure(Discounts.HasSales);
            }

            if (!await discounts.DeleteIfUnsoldAsync(discount.Id))
            {
                return Result.Failure(Discounts.ChangedMeanwhile);
            }

            logger.LogInformation(
                "Discount {DiscountId} ({DiscountCode}) deleted by {ActorId}",
                discount.Id, discount.Code, deletedBy);

            return Result.Success();
        }
    }
}