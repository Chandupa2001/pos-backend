using JustPOS.Domain.Enums;

namespace JustPOS.Infrastructure.Persistence.Entities
{
    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public Guid ProductId { get; set; }
        public Guid? StockItemId { get; set; }
        public Guid? DiscountId { get; set; }

        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public ProductType ProductType { get; set; }

        public int Quantity { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal UnitCost { get; set; }

        public string? DiscountCode { get; set; }
        public DiscountType? DiscountType { get; set; }
        public decimal? DiscountValue { get; set; }
    }
}