using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;
using JustPOS.Domain.RepositoryInterface;
using JustPOS.Infrastructure.Persistence.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace JustPOS.Infrastructure.Repository
{
    public class UserRepository(JustPOSDbContext context)
        : GenericRepository<UserDomain, User>(context), IUserRepository
    {
        public async Task<UserDomain?> GetByUsernameAsync(string username)
        {
            var entity = await Entities
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Username == username);

            return entity?.Adapt<UserDomain>();
        }

        public Task<bool> EmailExistsAsync(string email)
        {
            return Entities.AnyAsync(x => x.Email == email);
        }

        public Task<bool> UsernameExistsAsync(string username)
        {
            return Entities.AnyAsync(x => x.Username == username);
        }

        public async Task UpdateLastLoginAsync(Guid userId, DateTime loginAtUtc)
        {
            // Runs directly in the database, so a login doesn't change UpdatedAt or UpdatedBy
            await Entities
                .Where(x => x.Id == userId)
                .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.LastLoginAt, loginAtUtc));
        }

        public async Task<bool> UpdateIsActiveStatusAsync(Guid userId, bool isActive, string? updatedBy)
        {
            var user = await Entities.FindAsync(userId);
            if (user is null)
            {
                return false;
            }

            user.IsActive = isActive;
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdatedBy = updatedBy;
            return true;
        }

        public Task<bool> AdminExistsAsync()
        {
            return Entities.AnyAsync(x => x.Role == UserRole.Admin);
        }
    }
}