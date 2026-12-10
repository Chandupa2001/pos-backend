using JustPOS.Domain.DomainEntities;

namespace JustPOS.Domain.RepositoryInterface
{
    public interface IDiscountRepository : IGenericRepository<DiscountDomain>
    {
        Task<string?> AddIfNoOverlapAsync(DiscountDomain discount);

        Task<bool> AnyForStockItemsAsync(IReadOnlyCollection<Guid> stockItemIds);
    }
}