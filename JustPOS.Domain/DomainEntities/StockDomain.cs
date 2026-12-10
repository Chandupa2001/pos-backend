namespace JustPOS.Domain.DomainEntities
{
    public class StockDomain
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? Notes { get; set; }
        public Guid SupplierId { get; set; }

        // Filled only when stock is read together with its supplier
        public string? SupplierCode { get; set; }
        public string? SupplierName { get; set; }

        // Set by the database context, only read back
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<StockItemDomain> Items { get; set; } = [];
    }
}