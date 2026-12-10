namespace JustPOS.Infrastructure.Persistence.Entities
{
    public class Supplier : BaseAuditableEntity
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? ContactPerson { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
    }
}