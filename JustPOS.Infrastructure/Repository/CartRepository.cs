using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.RepositoryInterface;
using JustPOS.Infrastructure.Persistence.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace JustPOS.Infrastructure.Repository
{
    public class CartRepository(JustPOSDbContext context) :
        GenericRepository<CartItemDomain, CartItem>(context), ICartRepository
    {
        private readonly JustPOSDbContext _context = context;

        public async Task<int?> AddQuantityAsync(CartItemDomain item, int lineLimit, int? stockItemLimit)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await LockCartAsync(item.UserId);

            // Every line of this stock item, because full price and discounted lines share its stock
            var lines = await GetLinesSharingStockAsync(item.UserId, item.ProductId, item.StockItemId);
            var line = lines.FirstOrDefault(x => x.DiscountId == item.DiscountId);

            var max = MaxQuantity(lines, line, lineLimit, stockItemLimit);
            var quantity = (line?.Quantity ?? 0) + item.Quantity;

            if (quantity > max)
                return max;

            if (line is null)
            {
                await AddAsync(item);
            }
            else
            {
                line.Quantity = quantity;
                line.OriginalPrice = item.OriginalPrice;
                line.UnitPrice = item.UnitPrice;
            }

            await CommitAsync();
            await transaction.CommitAsync();

            return null;
        }

        // One change to a cart at a time, so a double click cannot lose or repeat units.
        // The lock ends with the transaction
        private Task LockCartAsync(Guid userId)
        {
            var resource = $"Cart-{userId}";

            return _context.Database.ExecuteSqlAsync(
                $"EXEC sp_getapplock @Resource = {resource}, @LockMode = 'Exclusive', @LockOwner = 'Transaction'");
        }

        public async Task<IReadOnlyList<CartItemDomain>> GetByUserAsync(Guid userId)
        {
            return await Entities
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .OrderBy(x => x.CreatedAt)
                .ProjectToType<CartItemDomain>()
                .ToListAsync();
        }

        public async Task<bool> RemoveAsync(Guid userId, Guid cartItemId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await LockCartAsync(userId);

            // The user id is part of the filter, so nobody can remove from another cart
            var deleted = await Entities
                .Where(x => x.Id == cartItemId && x.UserId == userId)
                .ExecuteDeleteAsync();

            await transaction.CommitAsync();

            return deleted > 0;
        }

        public async Task<int?> SetQuantityAsync(Guid userId, Guid cartItemId, int quantity, int lineLimit, int? stockItemLimit)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await LockCartAsync(userId);

            var line = await Entities.FirstOrDefaultAsync(x => x.Id == cartItemId && x.UserId == userId);
            if (line is null)
                return null;

            var lines = await GetLinesSharingStockAsync(userId, line.ProductId, line.StockItemId);

            // Only an increase is limited, so a line that can no longer be sold can still be lowered.
            // Decided here, under the lock, so it uses the quantity the line has now
            var max = MaxQuantity(lines, line, lineLimit, stockItemLimit);
            if (quantity > line.Quantity && quantity > max)
                return max;

            line.Quantity = quantity;

            await CommitAsync();
            await transaction.CommitAsync();

            return null;
        }

        // Every line of a stock item, because full price and discounted lines share its stock
        private Task<List<CartItem>> GetLinesSharingStockAsync(Guid userId, Guid productId, Guid? stockItemId)
        {
            return Entities
                .Where(x => x.UserId == userId
                    && x.ProductId == productId
                    && x.StockItemId == stockItemId)
                .ToListAsync();
        }

        private static int MaxQuantity(List<CartItem> lines, CartItem? line, int lineLimit, int? stockItemLimit)
        {
            if (stockItemLimit is null)
                return lineLimit;

            var otherLines = lines.Where(x => x != line).Sum(x => x.Quantity);

            return Math.Max(Math.Min(lineLimit, stockItemLimit.Value - otherLines), 0);
        }

        public async Task<int> ClearAsync(Guid userId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await LockCartAsync(userId);

            var deleted = await Entities
                .Where(x => x.UserId == userId)
                .ExecuteDeleteAsync();

            await transaction.CommitAsync();

            return deleted;
        }
    }
}