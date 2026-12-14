using JustPOS.Domain.DomainEntities;

namespace JustPOS.Domain.RepositoryInterface
{
    public interface ICartRepository : IGenericRepository<CartItemDomain>
    {
        Task<int?> AddQuantityAsync(CartItemDomain item, int lineLimit, int? stockItemLimit);

        Task<IReadOnlyList<CartItemDomain>> GetByUserAsync(Guid userId);

        Task<bool> RemoveAsync(Guid userId, Guid cartItemId);

        Task<int?> SetQuantityAsync(Guid userId, Guid cartItemId, int quantity, int lineLimit, int? stockItemLimit);

        Task<int> ClearAsync(Guid userId);
    }
}