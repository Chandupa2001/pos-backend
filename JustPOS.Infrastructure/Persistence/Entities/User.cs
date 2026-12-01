using JustPOS.Domain.Enums;

namespace JustPOS.Infrastructure.Persistence.Entities
{
    public class User : BaseAuditableEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public string HashedPassword { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime? LastLoginAt { get; set; }

    }
}
