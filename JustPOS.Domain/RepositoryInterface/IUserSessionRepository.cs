using JustPOS.Domain.DomainEntities;

namespace JustPOS.Domain.RepositoryInterface
{
    public interface IUserSessionRepository : IGenericRepository<UserSessionDomain>
    {
        // These delete immediately, without CommitAsync
        Task DeleteAsync(Guid sessionId);

        Task DeleteByUserAsync(Guid userId, Guid? exceptSessionId = null);

        Task DeleteExpiredAsync(DateTime utcNow);
    }
}