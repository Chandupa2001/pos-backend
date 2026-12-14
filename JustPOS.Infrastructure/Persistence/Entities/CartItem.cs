namespace JustPOS.Infrastructure.Persistence.Entities
{
    // A user's cart is simply their cart items
    public class CartItem : BaseAuditableEntity
    {
        public int Quantity { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal UnitPrice { get; set; }

        public Guid UserId { get; set; }

        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;

        // Only for inventory products
        public Guid? StockItemId { get; set; }
        public StockItem? StockItem { get; set; }

        public Guid? DiscountId { get; set; }
        public Discount? Discount { get; set; }
    }
}