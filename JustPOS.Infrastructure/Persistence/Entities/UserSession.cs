namespace JustPOS.Infrastructure.Persistence.Entities
{
    public class UserSession : BaseAuditableEntity
    {
        public Guid UserId { get; set; }
        public DateTime ExpiresAt { get; set; }

    }
}