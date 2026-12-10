namespace JustPOS.Infrastructure.Persistence.Entities
{
    public class Stock : BaseAuditableEntity
    {
        public string Code { get; set; } = null!;
        public decimal TotalPrice { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? Notes { get; set; }

        public Guid SupplierId { get; set; }
        public Supplier Supplier { get; set; } = null!;

        public ICollection<StockItem> Items { get; set; } = new List<StockItem>();
    }
}