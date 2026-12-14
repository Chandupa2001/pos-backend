using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;
using JustPOS.Domain.RepositoryInterface;
using JustPOS.Infrastructure.Persistence.Entities;
using Mapster;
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
            await LockDiscountsAsync();

            if (await HasOverlapAsync(discount))
                return null;

            discount.Code = await NextCodeAsync();

            await AddAsync(discount);
            await CommitAsync();
            await transaction.CommitAsync();

            return discount.Code;
        }

        public Task<DiscountDomain?> GetByCodeAsync(string code)
        {
            return Entities
                .AsNoTracking()
                .Where(x => x.Code == code)
                .ProjectToType<DiscountDomain>()
                .FirstOrDefaultAsync();
        }

        public async Task<DiscountSaveResult> UpdateIfNoOverlapAsync(DiscountDomain before, DiscountDomain after, string actorId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await LockDiscountsAsync();

            // A discount that is switched off cannot clash until it is switched on again
            if (after.IsActive && await HasOverlapAsync(after))
                return DiscountSaveResult.Overlapping;

            // Saved only while the quantities are still the ones that were read, so a sale is never undone.
            // ExecuteUpdate skips the audit config, so the audit fields are set here
            var updated = await Entities
                .Where(x => x.Id == before.Id
                    && x.Type == before.Type
                    && x.Value == before.Value
                    && x.Quantity == before.Quantity
                    && x.RemainingQuantity == before.RemainingQuantity
                    && x.StartDate == before.StartDate
                    && x.EndDate == before.EndDate
                    && x.IsActive == before.IsActive)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Type, after.Type)
                    .SetProperty(x => x.Value, after.Value)
                    .SetProperty(x => x.Quantity, after.Quantity)
                    .SetProperty(x => x.RemainingQuantity, after.RemainingQuantity)
                    .SetProperty(x => x.StartDate, after.StartDate)
                    .SetProperty(x => x.EndDate, after.EndDate)
                    .SetProperty(x => x.UpdatedBy, actorId)
                    .SetProperty(x => x.UpdatedAt, DateTime.UtcNow));

            if (updated == 0)
                return DiscountSaveResult.ChangedMeanwhile;

            await transaction.CommitAsync();
            return DiscountSaveResult.Saved;
        }

        public Task<bool> AnyForStockItemsAsync(IReadOnlyCollection<Guid> stockItemIds)
        {
            return Entities.AnyAsync(x => x.StockItemId != null && stockItemIds.Contains(x.StockItemId.Value));
        }

        // Discounts are saved one at a time, so two requests cannot both pass the
        // overlap check or get the same code. The lock ends with the transaction
        private Task LockDiscountsAsync()
        {
            return _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_getapplock @Resource = 'Discounts', @LockMode = 'Exclusive', @LockOwner = 'Transaction'");
        }

        // Only discounts that are on and not yet expired can overlap
        private Task<bool> HasOverlapAsync(DiscountDomain discount)
        {
            var now = DateTime.UtcNow;

            return Entities.AnyAsync(x => x.Id != discount.Id
                && x.ProductId == discount.ProductId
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

        public async Task<bool> UpdateIsActiveStatusAsync(Guid id, bool isActive)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await LockDiscountsAsync();

            var discount = await Entities.FirstAsync(x => x.Id == id);

            if (isActive && await HasOverlapAsync(discount.Adapt<DiscountDomain>()))
                return false;

            // Only the status column is written, and the audit fields are set automatically
            discount.IsActive = isActive;

            await CommitAsync();
            await transaction.CommitAsync();

            return true;
        }

        public async Task<IReadOnlyList<DiscountDomain>> GetActiveAsync(DateTime utcNow)
        {
            return await Entities
                .AsNoTracking()
                .Where(x => x.IsActive
                    && x.StartDate <= utcNow
                    && x.EndDate >= utcNow
                    && x.RemainingQuantity > 0)
                .ProjectToType<DiscountDomain>()
                .ToListAsync();
        }

        public async Task<bool> DeleteIfUnsoldAsync(Guid id)
        {
            // Checked and deleted in one statement, so a sale at the same moment is not lost
            var deleted = await Entities
                .Where(x => x.Id == id && x.RemainingQuantity == x.Quantity)
                .ExecuteDeleteAsync();

            return deleted > 0;
        }

        public async Task<IReadOnlyList<DiscountDomain>> GetUnexpiredByProductAsync(Guid productId)
        {
            var now = DateTime.UtcNow;

            return await Entities
                .AsNoTracking()
                .Where(x => x.ProductId == productId && x.EndDate >= now)
                .ProjectToType<DiscountDomain>()
                .ToListAsync();
        }
    }
}