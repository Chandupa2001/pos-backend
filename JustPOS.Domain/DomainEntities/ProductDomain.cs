using JustPOS.Domain.Enums;

namespace JustPOS.Domain.DomainEntities
{
    public class ProductDomain
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public ProductType Type { get; set; }
        public int QuantityInStock { get; set; }
        public int MinStock { get; set; }
        public decimal? SellingPrice { get; set; }
        public decimal? CostPrice { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImagePublicId { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid CategoryId { get; set; }
        public string? CategoryName { get; set; }

    }
}
