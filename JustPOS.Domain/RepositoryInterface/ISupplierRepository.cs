using JustPOS.Domain.DomainEntities;

namespace JustPOS.Domain.RepositoryInterface
{
    public interface ISupplierRepository : IGenericRepository<SupplierDomain>
    {
        Task<bool> CodeExistsAsync(string code);

        Task<bool> NameExistsAsync(string name);

        Task<bool> EmailExistsAsync(string email);

        Task<SupplierDomain?> GetByCodeAsync(string code);

        Task<bool> UpdateIsActiveStatusAsync(string code, bool isActive);
    }
}