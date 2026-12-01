using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.RepositoryInterface;
using JustPOS.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace JustPOS.Infrastructure.Repository
{
    public class UserSessionRepository(JustPOSDbContext context)
        : GenericRepository<UserSessionDomain, UserSession>(context), IUserSessionRepository
    {
        public Task DeleteAsync(Guid sessionId)
        {
            return Entities.Where(x => x.Id == sessionId).ExecuteDeleteAsync();
        }

        public Task DeleteByUserAsync(Guid userId, Guid? exceptSessionId = null)
        {
            return Entities
                .Where(x => x.UserId == userId && x.Id != exceptSessionId)
                .ExecuteDeleteAsync();
        }

        public Task DeleteExpiredAsync(DateTime utcNow)
        {
            return Entities.Where(x => x.ExpiresAt <= utcNow).ExecuteDeleteAsync();
        }
    }
}