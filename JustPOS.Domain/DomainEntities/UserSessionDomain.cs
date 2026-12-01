namespace JustPOS.Domain.DomainEntities
{
    public class UserSessionDomain
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}