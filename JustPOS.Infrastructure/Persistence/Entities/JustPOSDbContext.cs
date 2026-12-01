using JustPOS.Application.Contracts;
using Microsoft.EntityFrameworkCore;

namespace JustPOS.Infrastructure.Persistence.Entities
{
    public class JustPOSDbContext : DbContext
    {
        private readonly ICurrentUserService _currentUser;

        public JustPOSDbContext(
            DbContextOptions<JustPOSDbContext> options,
            ICurrentUserService currentUser)
            : base(options)
        {
            _currentUser = currentUser;
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ApplyAuditConfig();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = new CancellationToken())
        {
            ApplyAuditConfig();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void ApplyAuditConfig()
        {
            var actorId = _currentUser.GetCurrentUserId() ?? "System";
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<BaseAuditableEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedBy = actorId;
                        entry.Entity.CreatedAt = now;
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedBy = actorId;
                        entry.Entity.UpdatedAt = now;

                        // The creation values never change after the insert
                        entry.Property(x => x.CreatedBy).IsModified = false;
                        entry.Property(x => x.CreatedAt).IsModified = false;
                        break;
                }
            }
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<UserSession> UserSessions => Set<UserSession>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(user =>
            {
                user.Property(x => x.Name).HasMaxLength(100);
                user.Property(x => x.Username).HasMaxLength(30);
                user.Property(x => x.Email).HasMaxLength(256);
                user.Property(x => x.HashedPassword).HasMaxLength(100);
                user.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);

                user.HasIndex(x => x.Username).IsUnique();
                user.HasIndex(x => x.Email).IsUnique();
            });

            modelBuilder.Entity<UserSession>(session =>
            {
                session.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                session.HasIndex(x => x.ExpiresAt);
            });
        }
    }
}
