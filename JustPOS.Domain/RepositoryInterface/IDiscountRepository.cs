using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;

namespace JustPOS.Domain.RepositoryInterface
{
    public interface IDiscountRepository : IGenericRepository<DiscountDomain>
    {
        Task<string?> AddIfNoOverlapAsync(DiscountDomain discount);

        Task<bool> AnyForStockItemsAsync(IReadOnlyCollection<Guid> stockItemIds);

        Task<DiscountDomain?> GetByCodeAsync(string code);

        // before is the discount as it was read, after is what to save
        Task<DiscountSaveResult> UpdateIfNoOverlapAsync(DiscountDomain before, DiscountDomain after, string actorId);

        Task<bool> UpdateIsActiveStatusAsync(Guid id, bool isActive);

        // Switched on, running at this time and with units left
        Task<IReadOnlyList<DiscountDomain>> GetActiveAsync(DateTime utcNow);

        // Returns false if it has sales or no longer exists
        Task<bool> DeleteIfUnsoldAsync(Guid id);

        // The product's discounts that are running or can still run, including its stock items'
        Task<IReadOnlyList<DiscountDomain>> GetUnexpiredByProductAsync(Guid productId);
    }
}