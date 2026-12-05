using JustPOS.Domain.DomainEntities;

namespace JustPOS.Domain.RepositoryInterface
{
    public interface ICategoryRepository : IGenericRepository<CategoryDomain>
    {
        Task<bool> CategoryExistsAsync(string name);
        Task<CategoryDomain?> GetByNameAsync(string name);
    }
}
