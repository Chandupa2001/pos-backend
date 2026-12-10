using JustPOS.Domain.Enums;

namespace JustPOS.Domain.DomainEntities
{
    public class DiscountDomain
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public DiscountType Type { get; set; }
        public decimal Value { get; set; }
        public int Quantity { get; set; }
        public int RemainingQuantity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid ProductId { get; set; }

        // Only for inventory products
        public Guid? StockItemId { get; set; }

        // Filled only when discounts are read from the database
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? StockItemStockCode { get; set; }

        // Worked out from the dates, so no background job has to keep it up to date
        public DiscountStatus GetStatus(DateTime utcNow)
        {
            if (EndDate < utcNow) return DiscountStatus.Expired;
            if (!IsActive) return DiscountStatus.Inactive;
            if (StartDate > utcNow) return DiscountStatus.Scheduled;
            return DiscountStatus.Active;
        }
    }
}