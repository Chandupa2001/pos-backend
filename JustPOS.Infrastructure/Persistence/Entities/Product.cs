using JustPOS.Domain.Enums;

namespace JustPOS.Infrastructure.Persistence.Entities
{
    public class Product : BaseAuditableEntity
    {
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public ProductType Type { get; set; }
        public int QuantityInStock { get; set; }
        public int MinStock { get; set; }
        public decimal? SellingPrice { get; set; }
        public decimal? CostPrice { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImagePublicId { get; set; }
        public bool IsActive { get; set; } = true;

        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
        public ICollection<Discount> Discounts { get; set; } = new List<Discount>();
    }
}