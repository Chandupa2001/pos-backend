using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;
using JustPOS.Domain.RepositoryInterface;
using JustPOS.Infrastructure.Persistence.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace JustPOS.Infrastructure.Repository
{
    public class OrderRepository(JustPOSDbContext context) :
        GenericRepository<OrderDomain, Order>(context), IOrderRepository
    {
        private readonly JustPOSDbContext _context = context;

        public async Task<PlaceOrderResult> PlaceAsync(OrderDomain order, IReadOnlyList<CartItemDomain> cartLines)
        {
            // Leaving before CommitAsync rolls everything back
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await _context.LockCartAsync(order.UserId);

            // The cart must still be the one the totals were worked out from.
            // This also stops a double click from selling the same cart twice
            var cart = await _context.CartItems.Where(x => x.UserId == order.UserId).ToListAsync();
            var unchanged = cart.Count == cartLines.Count && cart.All(item => cartLines.Any(line =>
                line.Id == item.Id && line.Quantity == item.Quantity && line.UnitPrice == item.UnitPrice));
            if (!unchanged)
                return PlaceOrderResult.Failed(CheckoutFailure.CartChanged);

            var failure = await TakeStockAsync(order)
                ?? await CheckMadeToOrderPricesAsync(order)
                ?? await TakeDiscountsAsync(order);
            if (failure is not null)
                return failure;

            var lowStock = await TakeProductQuantitiesAsync(order);
            if (lowStock.Failure is not null)
                return lowStock;

            var entity = order.Adapt<Order>();
            _context.Orders.Add(entity);
            _context.CartItems.RemoveRange(cart);

            await CommitAsync();
            await transaction.CommitAsync();

            order.OrderNumber = entity.OrderNumber;
            order.CreatedAt = entity.CreatedAt;

            return lowStock;
        }

        // Each update only happens while there is still enough, so two sales cannot take the same units.
        // Rows are updated in id order, so two sales cannot block each other
        private async Task<PlaceOrderResult?> TakeStockAsync(OrderDomain order)
        {
            var lines = order.Items
                .Where(item => item.StockItemId is not null)
                .GroupBy(item => item.StockItemId!.Value)
                .OrderBy(group => group.Key);

            foreach (var group in lines)
            {
                var quantity = group.Sum(item => item.Quantity);
                var price = group.First().OriginalPrice;

                var updated = await _context.StockItems
                    .Where(x => x.Id == group.Key && x.QuantityRemaining >= quantity && x.SellingPrice == price)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.QuantityRemaining, x => x.QuantityRemaining - quantity)
                        .SetProperty(x => x.UpdatedBy, order.UserId.ToString())
                        .SetProperty(x => x.UpdatedAt, DateTime.UtcNow));

                if (updated == 0)
                    return PlaceOrderResult.Failed(CheckoutFailure.OutOfStock, group.First().ProductName);
            }

            return null;
        }

        private async Task<PlaceOrderResult?> CheckMadeToOrderPricesAsync(OrderDomain order)
        {
            foreach (var item in order.Items.Where(item => item.StockItemId is null))
            {
                var samePrice = await _context.Products.AnyAsync(x => x.Id == item.ProductId
                    && x.IsActive
                    && x.SellingPrice == item.OriginalPrice);

                if (!samePrice)
                    return PlaceOrderResult.Failed(CheckoutFailure.PriceChanged, item.ProductName);
            }

            return null;
        }

        private async Task<PlaceOrderResult?> TakeDiscountsAsync(OrderDomain order)
        {
            var now = DateTime.UtcNow;
            var lines = order.Items.Where(item => item.DiscountId is not null).OrderBy(item => item.DiscountId);

            foreach (var item in lines)
            {
                // The type and value must still be the ones the price was worked out with
                var updated = await _context.Discounts
                    .Where(x => x.Id == item.DiscountId
                        && x.IsActive
                        && x.StartDate <= now
                        && x.EndDate >= now
                        && x.Type == item.DiscountType
                        && x.Value == item.DiscountValue
                        && x.RemainingQuantity >= item.Quantity)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.RemainingQuantity, x => x.RemainingQuantity - item.Quantity)
                        .SetProperty(x => x.UpdatedBy, order.UserId.ToString())
                        .SetProperty(x => x.UpdatedAt, now));

                if (updated == 0)
                    return PlaceOrderResult.Failed(CheckoutFailure.DiscountUnavailable, item.ProductName);
            }

            return null;
        }

        private async Task<PlaceOrderResult> TakeProductQuantitiesAsync(OrderDomain order)
        {
            var lowStock = new List<ProductDomain>();

            var lines = order.Items
                .Where(item => item.StockItemId is not null)
                .GroupBy(item => item.ProductId)
                .OrderBy(group => group.Key);

            foreach (var group in lines)
            {
                var quantity = group.Sum(item => item.Quantity);

                var updated = await _context.Products
                    .Where(x => x.Id == group.Key && x.IsActive && x.QuantityInStock >= quantity)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.QuantityInStock, x => x.QuantityInStock - quantity)
                        .SetProperty(x => x.UpdatedBy, order.UserId.ToString())
                        .SetProperty(x => x.UpdatedAt, DateTime.UtcNow));

                if (updated == 0)
                    return PlaceOrderResult.Failed(CheckoutFailure.OutOfStock, group.First().ProductName);

                var product = await _context.Products
                    .AsNoTracking()
                    .Where(x => x.Id == group.Key)
                    .ProjectToType<ProductDomain>()
                    .FirstAsync();

                // Only when this sale is what took it to the minimum
                if (product.QuantityInStock <= product.MinStock && product.QuantityInStock + quantity > product.MinStock)
                    lowStock.Add(product);
            }

            return new PlaceOrderResult(null, null, lowStock);
        }
    }
}