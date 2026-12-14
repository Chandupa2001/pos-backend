using JustPOS.Application.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Order;
using JustPOS.Application.DTOs.Response;
using JustPOS.Application.Validators.Order;
using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;
using JustPOS.Domain.RepositoryInterface;
using Microsoft.Extensions.Logging;
using static JustPOS.Application.Constants.ErrorConstants;

namespace JustPOS.Application.Implementations
{
    public class OrderService(
        IOrderRepository orders,
        ICartRepository carts,
        IDiscountRepository discounts,
        ILogger<OrderService> logger) : IOrderService
    {
        public async Task<Result<OrderResponseDto>> CheckoutAsync(CheckoutRequestDto request, Guid userId, string username)
        {
            var validationError = OrderRequestValidator.CheckoutValidation(request);
            if (validationError is not null)
            {
                return Result.Failure<OrderResponseDto>(Orders.InvalidInput(validationError));
            }

            var paymentMethod = Enum.Parse<PaymentMethod>(request.PaymentMethod, ignoreCase: true);

            var lines = await carts.GetByUserAsync(userId);
            if (lines.Count == 0)
            {
                return Result.Failure<OrderResponseDto>(Orders.EmptyCart);
            }

            var activeDiscounts = (await discounts.GetActiveAsync(DateTime.UtcNow))
                .ToDictionary(discount => discount.Id);

            // 1. Every line must still be sellable at the price the cashier saw
            var order = new OrderDomain
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Username = username,
                PaymentMethod = paymentMethod
            };

            foreach (var line in lines)
            {
                var name = line.ProductName!;
                var isInventory = line.ProductType == ProductType.INVENTORY;

                // The type must not have changed since the line was added
                if (!line.ProductIsActive || !line.ProductCategoryIsActive || isInventory != (line.StockItemId is not null))
                {
                    return Result.Failure<OrderResponseDto>(Orders.ProductUnavailable(name));
                }

                DiscountDomain? discount = null;
                if (line.DiscountId is not null && !activeDiscounts.TryGetValue(line.DiscountId.Value, out discount))
                {
                    return Result.Failure<OrderResponseDto>(Orders.DiscountUnavailable(name));
                }

                var price = isInventory ? line.StockItemSellingPrice : line.ProductSellingPrice;
                if (price is null || price != line.OriginalPrice || (discount?.ApplyTo(price.Value) ?? price) != line.UnitPrice)
                {
                    return Result.Failure<OrderResponseDto>(Orders.PriceChanged(name));
                }

                order.Items.Add(new OrderItemDomain
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    ProductId = line.ProductId,
                    StockItemId = line.StockItemId,
                    DiscountId = line.DiscountId,
                    ProductCode = line.ProductCode!,
                    ProductName = name,
                    ProductType = line.ProductType,
                    Quantity = line.Quantity,
                    OriginalPrice = line.OriginalPrice,
                    UnitPrice = line.UnitPrice,
                    UnitCost = (isInventory ? line.StockItemUnitCost : line.ProductCostPrice) ?? 0,
                    DiscountCode = discount?.Code,
                    DiscountType = discount?.Type,
                    DiscountValue = discount?.Value
                });
            }

            // 2. The totals are worked out here, never taken from the request
            order.TotalAmount = order.Items.Sum(item => item.Subtotal);
            order.TotalDiscount = order.Items.Sum(item => (item.OriginalPrice - item.UnitPrice) * item.Quantity);

            if (paymentMethod == PaymentMethod.Cash)
            {
                if (request.CashReceived < order.TotalAmount)
                {
                    return Result.Failure<OrderResponseDto>(Orders.CashInsufficient(order.TotalAmount));
                }

                order.CashReceived = request.CashReceived;
                order.ChangeGiven = request.CashReceived - order.TotalAmount;
            }

            // 3. Saved together with the stock, discount and cart changes
            var result = await orders.PlaceAsync(order, lines);
            if (result.Failure is not null)
            {
                return Result.Failure<OrderResponseDto>(result.Failure switch
                {
                    CheckoutFailure.PriceChanged => Orders.PriceChanged(result.ProductName!),
                    CheckoutFailure.OutOfStock => Orders.OutOfStock(result.ProductName!),
                    CheckoutFailure.DiscountUnavailable => Orders.DiscountUnavailable(result.ProductName!),
                    _ => Orders.CartChanged
                });
            }

            logger.LogInformation(
                "Order {OrderId} ({OrderNumber}) created with {ItemCount} items, total {TotalAmount}, paid by {PaymentMethod}, by {ActorId}",
                order.Id, order.OrderNumber, order.Items.Count, order.TotalAmount, order.PaymentMethod, userId);

            foreach (var product in result.LowStock)
            {
                logger.LogWarning(
                    "Product {ProductId} ({ProductCode}) fell to {Quantity}, at or below its minimum of {MinStock}",
                    product.Id, product.Code, product.QuantityInStock, product.MinStock);
            }

            return Result.Success(ToResponse(order, includeCost: false));
        }

        public async Task<Result<IReadOnlyList<OrderResponseDto>>> GetAllAsync()
        {
            var allOrders = await orders.GetAllAsync();

            IReadOnlyList<OrderResponseDto> response = allOrders
                .OrderByDescending(order => order.OrderNumber)
                .Select(order => ToResponse(order, includeCost: true))
                .ToList();

            return Result.Success(response);
        }

        private static OrderResponseDto ToResponse(OrderDomain order, bool includeCost) => new(
            order.Id,
            order.OrderNumber,
            order.Username,
            order.PaymentMethod.ToString().ToLowerInvariant(),
            order.TotalAmount,
            order.TotalDiscount,
            order.CashReceived,
            order.ChangeGiven,
            DateTime.SpecifyKind(order.CreatedAt, DateTimeKind.Utc),
            order.Items.Select(item => new OrderItemResponseDto(
                item.ProductId,
                item.StockItemId,
                item.ProductCode,
                item.ProductName,
                item.ProductType.ToString(),
                item.Quantity,
                item.OriginalPrice,
                item.UnitPrice,
                item.DiscountCode,
                item.DiscountType?.ToString().ToLowerInvariant(),
                item.DiscountValue,
                item.Subtotal,
                includeCost ? item.UnitCost : null)).ToList());
    }
}