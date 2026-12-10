using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;
using JustPOS.Domain.RepositoryInterface;
using JustPOS.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Mapster;

namespace JustPOS.Infrastructure.Repository
{
    public class ProductRepository(JustPOSDbContext context) : 
        GenericRepository<ProductDomain, Product>(context), IProductRepository
    {
        public Task<bool> ProductExistsAsync(string code)
        {
            return Entities.AnyAsync(x => x.Code == code);
        }

        public async Task<bool> UpdateIsActiveStatusAsync(string code, bool isActive)
        {
            var product = await Entities.FirstOrDefaultAsync(x => x.Code == code);
            if (product is null)
            {
                return false;
            }

            product.IsActive = isActive;

            return true;
        }

        public async Task<IReadOnlyList<ProductDomain>> GetActiveNonInventoryAsync()
        {
            return await Entities
                .AsNoTracking()
                .Where(x => x.IsActive
                    && x.Category.IsActive
                    && x.Type == ProductType.NON_INVENTORY
                    && x.SellingPrice != null)
                .ProjectToType<ProductDomain>()
                .ToListAsync();
        }

        public async Task<bool> IsCategoryHaveProducts(Guid categoryId)
        {
            return await Entities.AnyAsync(x => x.CategoryId == categoryId);
        }

        public async Task<IReadOnlyList<ProductDomain>> GetByCodesAsync(IReadOnlyCollection<string> codes)
        {
            return await Entities
                .AsNoTracking()
                .Where(x => codes.Contains(x.Code))
                .ProjectToType<ProductDomain>()
                .ToListAsync();
        }
    }
}
