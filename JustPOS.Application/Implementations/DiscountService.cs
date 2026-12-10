using JustPOS.Application.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Discount;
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

        public Task<Result> EditDiscountAsync(EditDiscountRequestDto request, string updatedBy)
        {
            throw new NotImplementedException();
        }
    }
}