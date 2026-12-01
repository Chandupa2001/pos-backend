using JustPOS.Domain.DomainEntities;

namespace JustPOS.Domain.RepositoryInterface
{
    public interface IUserRepository : IGenericRepository<UserDomain>
    {
        Task<UserDomain?> GetByUsernameAsync(string username);

        Task<bool> EmailExistsAsync(string email);

        Task<bool> UsernameExistsAsync(string username);

        Task UpdateLastLoginAsync(Guid userId, DateTime loginAtUtc);

        Task<bool> UpdateIsActiveStatusAsync(Guid userId, bool isActive, string? updatedBy);

        Task<bool> AdminExistsAsync();
    }
}