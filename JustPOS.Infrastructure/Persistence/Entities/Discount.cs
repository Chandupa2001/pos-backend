using JustPOS.Domain.Enums;

namespace JustPOS.Infrastructure.Persistence.Entities
{
    public class Discount : BaseAuditableEntity
    {
        public string Code { get; set; } = null!;
        public DiscountType Type { get; set; }
        public decimal Value { get; set; }
        public int Quantity { get; set; }
        public int RemainingQuantity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; } = true;

        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public Guid? StockItemId { get; set; }
        public StockItem? StockItem { get; set; }
    }
}