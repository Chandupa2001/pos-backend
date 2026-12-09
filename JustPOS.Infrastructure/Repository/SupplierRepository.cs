using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.RepositoryInterface;
using JustPOS.Infrastructure.Persistence.Entities;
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
    }
}