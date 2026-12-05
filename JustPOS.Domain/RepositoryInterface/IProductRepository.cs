using JustPOS.Domain.DomainEntities;

namespace JustPOS.Domain.RepositoryInterface
{
    public interface IProductRepository : IGenericRepository<ProductDomain>
    {
        Task<bool> ProductExistsAsync(string code);
    }
}
