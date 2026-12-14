using JustPOS.Application.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Cart;
using JustPOS.Application.DTOs.Response;
using JustPOS.Application.Validators.Cart;
using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;
using JustPOS.Domain.RepositoryInterface;
using static JustPOS.Application.Constants.ErrorConstants;

namespace JustPOS.Application.Implementations
{
    public class CartService(
        ICartRepository carts,
        IProductRepository products,
        ICategoryRepository categories,
        IStockRepository stocks,
        IDiscountRepository discounts) : ICartService
    {
        public async Task<Result<bool>> AddAsync(AddCartItemRequestDto request, Guid userId)
        {
            // 1. Validate every input before any database query
            var validationError = CartRequestValidator.AddCartItemValidation(request);
            if (validationError is not null)
            {
                return Result.Failure<bool>(Carts.InvalidInput(validationError));
            }

            var product = (await products.GetByCodesAsync([request.ProductCode])).FirstOrDefault();
            if (product is null)
            {
                return Result.Failure<bool>(Carts.ProductNotFound);
            }

            // The same rule as the cashier list: the product and its category must be active
            var category = await categories.GetByIdAsync(product.CategoryId);
            if (!product.IsActive || category is null || !category.IsActive)
            {
                return Result.Failure<bool>(Carts.ProductInactive);
            }

            // 2. The price and the available units come from the server, never from the request
            decimal originalPrice;
            Guid? stockItemId = null;
            int? stockItemLimit = null;
            var lineLimit = CartRequestValidator.MaxQuantity;

            if (product.Type == ProductType.INVENTORY)
            {
                if (request.StockItemId is null)
                {
                    return Result.Failure<bool>(Carts.StockItemRequired);
                }

                var stockItem = (await stocks.GetItemsByProductAsync(product.Id))
                    .FirstOrDefault(x => x.Id == request.StockItemId);
                if (stockItem is null)
                {
                    return Result.Failure<bool>(Carts.StockItemNotFound);
                }

                if (stockItem.QuantityRemaining <= 0)
                {
                    return Result.Failure<bool>(Carts.OutOfStock);
                }

                originalPrice = stockItem.SellingPrice;
                stockItemId = stockItem.Id;
                stockItemLimit = stockItem.QuantityRemaining;
            }
            else
            {
                originalPrice = product.SellingPrice!.Value;
            }

            DiscountDomain? discount = null;
            if (request.DiscountCode is not null)
            {
                discount = await discounts.GetByCodeAsync(request.DiscountCode);

                // It must be running, have units left and belong to what is being added
                if (discount is null
                    || discount.ProductId != product.Id
                    || discount.StockItemId != stockItemId
                    || discount.RemainingQuantity <= 0
                    || discount.GetStatus(DateTime.UtcNow) != DiscountStatus.Active)
                {
                    return Result.Failure<bool>(Carts.DiscountUnavailable);
                }

                lineLimit = Math.Min(lineLimit, discount.RemainingQuantity);
            }

            var item = new CartItemDomain
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ProductId = product.Id,
                StockItemId = stockItemId,
                DiscountId = discount?.Id,
                Quantity = request.Quantity ?? 1,
                OriginalPrice = originalPrice,
                UnitPrice = discount?.ApplyTo(originalPrice) ?? originalPrice
            };

            // 3. The repository checks the limits against what is already in the cart
            var max = await carts.AddQuantityAsync(item, lineLimit, stockItemLimit);
            if (max is not null)
            {
                return Result.Failure<bool>(Carts.NotEnoughQuantity(max.Value));
            }

            var priceChanged = request.SellingPrice is not null && request.SellingPrice != item.UnitPrice;

            return Result.Success(priceChanged);
        }

        public async Task<Result<CartResponseDto>> GetAsync(Guid userId)
        {
            var lines = await carts.GetByUserAsync(userId);
            var activeDiscounts = (await discounts.GetActiveAsync(DateTime.UtcNow))
                .ToDictionary(discount => discount.Id);

            // Full price and discounted lines of a stock item share its units
            var stockItemQuantities = lines
                .Where(line => line.StockItemId is not null)
                .GroupBy(line => line.StockItemId!.Value)
                .ToDictionary(group => group.Key, group => group.Sum(line => line.Quantity));

            var items = lines.Select(line =>
            {
                var discount = line.DiscountId is null ? null : activeDiscounts.GetValueOrDefault(line.DiscountId.Value);

                var discountStillApplies = line.DiscountId is null
                    || (discount is not null && discount.RemainingQuantity >= line.Quantity);

                var enoughStock = line.StockItemId is null
                    || stockItemQuantities[line.StockItemId.Value] <= line.StockItemQuantityRemaining;

                var currentPrice = line.StockItemSellingPrice ?? line.ProductSellingPrice ?? line.OriginalPrice;
                var currentUnitPrice = discount?.ApplyTo(currentPrice) ?? currentPrice;

                return new CartItemResponseDto(
                    line.Id,
                    line.ProductId,
                    line.StockItemId,
                    line.ProductCode!,
                    line.ProductName!,
                    line.ProductType.ToString(),
                    line.ProductImageUrl,
                    line.Quantity,
                    line.OriginalPrice,
                    line.UnitPrice,
                    line.DiscountCode,
                    line.DiscountType?.ToString().ToLowerInvariant(),
                    line.DiscountValue,
                    line.Subtotal,
                    Available: line.ProductIsActive && line.ProductCategoryIsActive && discountStillApplies && enoughStock,
                    PriceChanged: currentUnitPrice != line.UnitPrice);
            }).ToList();

            return Result.Success(new CartResponseDto(items, items.Sum(item => item.Subtotal)));
        }

        public async Task<Result> RemoveAsync(RemoveCartItemRequestDto request, Guid userId)
        {
            // A missing or unknown id matches no line
            if (!await carts.RemoveAsync(userId, request.CartItemId))
            {
                return Result.Failure(Carts.ItemNotFound);
            }

            return Result.Success();
        }

        public async Task<Result> UpdateQuantityAsync(UpdateCartQuantityRequestDto request, Guid userId)
        {
            var validationError = CartRequestValidator.UpdateQuantityValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Carts.InvalidInput(validationError));
            }

            var line = (await carts.GetByUserAsync(userId)).FirstOrDefault(x => x.Id == request.CartItemId);
            if (line is null)
            {
                return Result.Failure(Carts.ItemNotFound);
            }

            var quantity = request.Quantity!.Value;
            if (quantity == 0)
            {
                await carts.RemoveAsync(userId, line.Id);
                return Result.Success();
            }

            // A line that can no longer be sold may be lowered, but not raised
            var isIncrease = quantity > line.Quantity;
            if (isIncrease && (!line.ProductIsActive || !line.ProductCategoryIsActive))
            {
                return Result.Failure(Carts.ProductInactive);
            }

            var lineLimit = CartRequestValidator.MaxQuantity;
            if (line.DiscountId is not null)
            {
                var discount = (await discounts.GetActiveAsync(DateTime.UtcNow))
                    .FirstOrDefault(x => x.Id == line.DiscountId);
                if (isIncrease && discount is null)
                {
                    return Result.Failure(Carts.DiscountUnavailable);
                }

                lineLimit = Math.Min(lineLimit, discount?.RemainingQuantity ?? 0);
            }

            // The repository applies these limits to increases only
            var max = await carts.SetQuantityAsync(userId, line.Id, quantity, lineLimit, line.StockItemQuantityRemaining);
            if (max is not null)
            {
                return Result.Failure(Carts.NotEnoughQuantity(max.Value));
            }

            return Result.Success();
        }

        public async Task<Result<bool>> ClearAsync(Guid userId)
        {
            var removed = await carts.ClearAsync(userId);

            return Result.Success(removed > 0);
        }
    }
}