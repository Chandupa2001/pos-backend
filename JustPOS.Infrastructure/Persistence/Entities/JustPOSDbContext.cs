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
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Stock> Stocks => Set<Stock>();
        public DbSet<StockItem> StockItems => Set<StockItem>();
        public DbSet<Discount> Discounts => Set<Discount>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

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

            modelBuilder.Entity<Category>(category =>
            {
                category.Property(x => x.Name).HasMaxLength(50);
                category.Property(x => x.Description).HasMaxLength(500);

                category.HasIndex(x => x.Name).IsUnique();
            });

            modelBuilder.Entity<Product>(product =>
            {
                product.Property(x => x.Name).HasMaxLength(100);
                product.Property(x => x.Code).HasMaxLength(20);
                product.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
                product.Property(x => x.SellingPrice).HasPrecision(18, 2);
                product.Property(x => x.CostPrice).HasPrecision(18, 2);
                product.Property(x => x.ImageUrl).HasMaxLength(500);
                product.Property(x => x.ImagePublicId).HasMaxLength(200);

                product.HasIndex(x => x.Code).IsUnique();

                // A category that still has products cannot be deleted
                product.HasOne(x => x.Category)
                    .WithMany(x => x.Products)
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Supplier>(supplier =>
            {
                supplier.Property(x => x.Code).HasMaxLength(20);
                supplier.Property(x => x.Name).HasMaxLength(100);
                supplier.Property(x => x.ContactPerson).HasMaxLength(100);
                supplier.Property(x => x.ContactNumber).HasMaxLength(20);
                supplier.Property(x => x.Email).HasMaxLength(256);

                supplier.HasIndex(x => x.Code).IsUnique();
                supplier.HasIndex(x => x.Name).IsUnique();
                supplier.HasIndex(x => x.Email).IsUnique();
            });

            modelBuilder.Entity<Stock>(stock =>
            {
                stock.Property(x => x.Code).HasMaxLength(20);
                stock.Property(x => x.TotalPrice).HasPrecision(18, 2);
                stock.Property(x => x.InvoiceNumber).HasMaxLength(60);
                stock.Property(x => x.Notes).HasMaxLength(1000);

                stock.HasIndex(x => x.Code).IsUnique();

                // A supplier that has stock records cannot be deleted
                stock.HasOne(x => x.Supplier)
                    .WithMany(x => x.Stocks)
                    .HasForeignKey(x => x.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<StockItem>(item =>
            {
                item.Property(x => x.UnitCost).HasPrecision(18, 2);
                item.Property(x => x.SellingPrice).HasPrecision(18, 2);

                // The database refuses to sell more than was received
                item.ToTable(table => table.HasCheckConstraint(
                    "CK_StockItems_QuantityRemaining",
                    "[QuantityRemaining] >= 0 AND [QuantityRemaining] <= [QuantityReceived]"));

                // The items belong to their stock receipt
                item.HasOne(x => x.Stock)
                    .WithMany(x => x.Items)
                    .HasForeignKey(x => x.StockId)
                    .OnDelete(DeleteBehavior.Cascade);

                // A product that has stock history cannot be deleted
                item.HasOne(x => x.Product)
                    .WithMany(x => x.StockItems)
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Discount>(discount =>
            {
                discount.Property(x => x.Code).HasMaxLength(20);
                discount.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
                discount.Property(x => x.Value).HasPrecision(18, 2);

                discount.HasIndex(x => x.Code).IsUnique();

                discount.ToTable(table =>
                {
                    table.HasCheckConstraint("CK_Discounts_Value",
                        "[Value] > 0 AND ([Type] <> 'Percentage' OR [Value] <= 100)");
                    table.HasCheckConstraint("CK_Discounts_Quantity",
                        "[Quantity] > 0 AND [RemainingQuantity] >= 0 AND [RemainingQuantity] <= [Quantity]");
                    table.HasCheckConstraint("CK_Discounts_Dates",
                        "[StartDate] < [EndDate]");
                });

                // A product or stock item that has discounts cannot be deleted
                discount.HasOne(x => x.Product)
                    .WithMany(x => x.Discounts)
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                discount.HasOne(x => x.StockItem)
                    .WithMany(x => x.Discounts)
                    .HasForeignKey(x => x.StockItemId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CartItem>(item =>
            {
                item.Property(x => x.OriginalPrice).HasPrecision(18, 2);
                item.Property(x => x.UnitPrice).HasPrecision(18, 2);

                item.ToTable(table => table.HasCheckConstraint("CK_CartItems_Values",
                    "[Quantity] > 0 AND [UnitPrice] >= 0 AND [UnitPrice] <= [OriginalPrice]"));

                // One line for each product, stock item and discount in a user's cart.
                // No filter, so that empty values also count as equal
                item.HasIndex(x => new { x.UserId, x.ProductId, x.StockItemId, x.DiscountId })
                    .IsUnique()
                    .HasFilter(null);

                // A cart is temporary: its lines go when what they point at is deleted
                item.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                item.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                item.HasOne(x => x.StockItem)
                    .WithMany()
                    .HasForeignKey(x => x.StockItemId)
                    .OnDelete(DeleteBehavior.Cascade);

                item.HasOne(x => x.Discount)
                    .WithMany()
                    .HasForeignKey(x => x.DiscountId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Order>(order =>
            {
                order.Property(x => x.OrderNumber).UseIdentityColumn();
                order.Property(x => x.Username).HasMaxLength(30);
                order.Property(x => x.PaymentMethod).HasConversion<string>().HasMaxLength(20);
                order.Property(x => x.TotalAmount).HasPrecision(18, 2);
                order.Property(x => x.TotalDiscount).HasPrecision(18, 2);
                order.Property(x => x.CashReceived).HasPrecision(18, 2);
                order.Property(x => x.ChangeGiven).HasPrecision(18, 2);

                order.HasIndex(x => x.OrderNumber).IsUnique();
                order.HasIndex(x => x.CreatedAt);

                order.ToTable(table => table.HasCheckConstraint("CK_Orders_Cash",
                    "[PaymentMethod] <> 'Cash' OR ([CashReceived] IS NOT NULL AND [CashReceived] >= [TotalAmount] AND [ChangeGiven] = [CashReceived] - [TotalAmount])"));
            });

            modelBuilder.Entity<OrderItem>(item =>
            {
                item.Property(x => x.ProductCode).HasMaxLength(20);
                item.Property(x => x.ProductName).HasMaxLength(100);
                item.Property(x => x.ProductType).HasConversion<string>().HasMaxLength(20);
                item.Property(x => x.OriginalPrice).HasPrecision(18, 2);
                item.Property(x => x.UnitPrice).HasPrecision(18, 2);
                item.Property(x => x.UnitCost).HasPrecision(18, 2);
                item.Property(x => x.DiscountCode).HasMaxLength(20);
                item.Property(x => x.DiscountType).HasConversion<string>().HasMaxLength(20);
                item.Property(x => x.DiscountValue).HasPrecision(18, 2);

                item.ToTable(table => table.HasCheckConstraint("CK_OrderItems_Values",
                    "[Quantity] > 0 AND [UnitPrice] >= 0 AND [UnitPrice] <= [OriginalPrice] AND [UnitCost] >= 0"));

                item.HasOne(x => x.Order)
                    .WithMany(x => x.Items)
                    .HasForeignKey(x => x.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Anything that has been sold cannot be deleted
                item.HasOne<Product>()
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                item.HasOne<StockItem>()
                    .WithMany()
                    .HasForeignKey(x => x.StockItemId)
                    .OnDelete(DeleteBehavior.Restrict);

                item.HasOne<Discount>()
                    .WithMany()
                    .HasForeignKey(x => x.DiscountId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
