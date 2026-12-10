using JustPOS.Domain.DomainEntities;

namespace JustPOS.Domain.RepositoryInterface
{
    public interface IProductRepository : IGenericRepository<ProductDomain>
    {
        Task<bool> ProductExistsAsync(string code);

        Task<bool> UpdateIsActiveStatusAsync(string code, bool isActive);

        Task<IReadOnlyList<ProductDomain>> GetActiveNonInventoryAsync();

        Task<bool> IsCategoryHaveProducts(Guid categoryId);

        Task<IReadOnlyList<ProductDomain>> GetByCodesAsync(IReadOnlyCollection<string> codes);
    }
}
