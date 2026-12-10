using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.RepositoryInterface;
using JustPOS.Infrastructure.Persistence.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace JustPOS.Infrastructure.Repository
{
    public class SupplierRepository(JustPOSDbContext context) :
        GenericRepository<SupplierDomain, Supplier>(context), ISupplierRepository
    {
        public Task<bool> CodeExistsAsync(string code)
        {
            return Entities.AnyAsync(x => x.Code == code);
        }

        public Task<bool> NameExistsAsync(string name)
        {
            return Entities.AnyAsync(x => x.Name == name);
        }

        public Task<bool> EmailExistsAsync(string email)
        {
            return Entities.AnyAsync(x => x.Email == email);
        }

        public Task<SupplierDomain?> GetByCodeAsync(string code)
        {
            return Entities
                .AsNoTracking()
                .Where(x => x.Code == code)
                .ProjectToType<SupplierDomain>()
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateIsActiveStatusAsync(string code, bool isActive)
        {
            var supplier = await Entities.FirstOrDefaultAsync(x => x.Code == code);
            if (supplier is null)
            {
                return false;
            }

            supplier.IsActive = isActive;

            return true;
        }
    }
}