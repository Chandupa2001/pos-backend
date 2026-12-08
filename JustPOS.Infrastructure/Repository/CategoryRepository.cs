using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.RepositoryInterface;
using JustPOS.Infrastructure.Persistence.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace JustPOS.Infrastructure.Repository
{
    public class CategoryRepository(JustPOSDbContext context) :
        GenericRepository<CategoryDomain, Category>(context), ICategoryRepository
    {
        public Task<bool> CategoryExistsAsync(string name)
        {
            return Entities.AnyAsync(x => x.Name == name);
        }

        public Task<CategoryDomain?> GetByNameAsync(string name)
        {
            return Entities
                .AsNoTracking()
                .Where(x => x.Name == name)
                .ProjectToType<CategoryDomain>()
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateIsActiveStatusAsync(string name, bool isActive)
        {
            var category = await Entities.FirstOrDefaultAsync(x => x.Name == name);
            if (category is null)
            {
                return false;
            }

            category.IsActive = isActive;

            return true;
        }

        public Task DeleteCategoryAsync(Guid Id)
        {
            return Entities
                .Where(x => x.Id == Id)
                .ExecuteDeleteAsync();
        }
    }
}
