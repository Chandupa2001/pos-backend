namespace JustPOS.Domain.DomainEntities
{
    public class StockItemDomain
    {
        public Guid Id { get; set; }
        public Guid StockId { get; set; }
        public Guid ProductId { get; set; }
        public int QuantityReceived { get; set; }
        public int QuantityRemaining { get; set; }
        public decimal UnitCost { get; set; }
        public decimal SellingPrice { get; set; }

        // Filled only when items are read together with their product
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }

        // Filled only when items are read from the database
        public string? StockCode { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}