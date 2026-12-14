namespace JustPOS.Infrastructure.Persistence.Entities
{
    public class StockItem : BaseAuditableEntity
    {
        public int QuantityReceived { get; set; }
        public int QuantityRemaining { get; set; }
        public decimal UnitCost { get; set; }
        public decimal SellingPrice { get; set; }

        public Guid StockId { get; set; }
        public Stock Stock { get; set; } = null!;

        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public ICollection<Discount> Discounts { get; set; } = new List<Discount>();
    }
}