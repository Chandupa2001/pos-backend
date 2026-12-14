using JustPOS.Domain.Enums;

namespace JustPOS.Domain.DomainEntities
{
    // A copy of what was sold, so later changes to products and prices do not alter past orders
    public class OrderItemDomain
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public Guid? StockItemId { get; set; }
        public Guid? DiscountId { get; set; }

        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public ProductType ProductType { get; set; }

        public int Quantity { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal UnitPrice { get; set; }

        // What one unit cost the business, for profit reports
        public decimal UnitCost { get; set; }

        public string? DiscountCode { get; set; }
        public DiscountType? DiscountType { get; set; }
        public decimal? DiscountValue { get; set; }

        public decimal Subtotal => UnitPrice * Quantity;
    }
}