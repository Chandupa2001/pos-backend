using JustPOS.Domain.DomainEntities;

namespace JustPOS.Domain.RepositoryInterface
{
    public interface ICategoryRepository : IGenericRepository<CategoryDomain>
    {
        Task<bool> CategoryExistsAsync(string name);

        Task<CategoryDomain?> GetByNameAsync(string name);

        Task<bool> UpdateIsActiveStatusAsync(string name, bool isActive);

        Task DeleteCategoryAsync(Guid Id);
    }
}
