using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.RepositoryInterface;
using JustPOS.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace JustPOS.Infrastructure.Repository
{
    public class DiscountRepository(JustPOSDbContext context) :
        GenericRepository<DiscountDomain, Discount>(context), IDiscountRepository
    {
        private const string CodePrefix = "DIS";

        private readonly JustPOSDbContext _context = context;

        public async Task<string?> AddIfNoOverlapAsync(DiscountDomain discount)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            // One discount is saved at a time, so two requests cannot both pass the
            // overlap check or get the same code. The lock ends with the transaction
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_getapplock @Resource = 'Discounts', @LockMode = 'Exclusive', @LockOwner = 'Transaction'");

            if (await HasOverlapAsync(discount))
                return null;

            discount.Code = await NextCodeAsync();

            await AddAsync(discount);
            await CommitAsync();
            await transaction.CommitAsync();

            return discount.Code;
        }

        public Task<bool> AnyForStockItemsAsync(IReadOnlyCollection<Guid> stockItemIds)
        {
            return Entities.AnyAsync(x => x.StockItemId != null && stockItemIds.Contains(x.StockItemId.Value));
        }

        // Only discounts that are on and not yet expired can overlap
        private Task<bool> HasOverlapAsync(DiscountDomain discount)
        {
            var now = DateTime.UtcNow;

            return Entities.AnyAsync(x => x.ProductId == discount.ProductId
                && x.StockItemId == discount.StockItemId
                && x.IsActive
                && x.EndDate >= now
                && x.StartDate <= discount.EndDate
                && x.EndDate >= discount.StartDate);
        }

        // DIS0001, DIS0002, ... The length is compared first so DIS10000 comes after DIS9999
        private async Task<string> NextCodeAsync()
        {
            var last = await Entities
                .OrderByDescending(x => x.Code.Length)
                .ThenByDescending(x => x.Code)
                .Select(x => x.Code)
                .FirstOrDefaultAsync();

            var number = last is null ? 0 : int.Parse(last[CodePrefix.Length..]);

            return $"{CodePrefix}{number + 1:D4}";
        }
    }
}