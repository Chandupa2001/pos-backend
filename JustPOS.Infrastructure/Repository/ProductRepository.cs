using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.RepositoryInterface;
using JustPOS.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace JustPOS.Infrastructure.Repository
{
    public class ProductRepository(JustPOSDbContext context) : 
        GenericRepository<ProductDomain, Product>(context), IProductRepository
    {
        public Task<bool> ProductExistsAsync(string code)
        {
            return Entities.AnyAsync(x => x.Code == code);
        }
    }
}
