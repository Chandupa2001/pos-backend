using JustPOS.Domain.Enums;

namespace JustPOS.Domain.DomainEntities
{
    public class CartItemDomain
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ProductId { get; set; }
        public Guid? StockItemId { get; set; }
        public Guid? DiscountId { get; set; }
        public int Quantity { get; set; }

        // The prices the cashier saw when the item was added. Checked again at checkout
        public decimal OriginalPrice { get; set; }
        public decimal UnitPrice { get; set; }

        // Filled only when items are read from the database
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public ProductType ProductType { get; set; }
        public string? ProductImageUrl { get; set; }
        public string? DiscountCode { get; set; }
        public DiscountType? DiscountType { get; set; }
        public decimal? DiscountValue { get; set; }

        public decimal Subtotal => UnitPrice * Quantity;

        // The current state of what the line points at, to see if it can still be sold
        public bool ProductIsActive { get; set; }
        public bool ProductCategoryIsActive { get; set; }
        public decimal? ProductSellingPrice { get; set; }
        public int? StockItemQuantityRemaining { get; set; }
        public decimal? StockItemSellingPrice { get; set; }

        public decimal? ProductCostPrice { get; set; }
        public decimal? StockItemUnitCost { get; set; }
    }
}