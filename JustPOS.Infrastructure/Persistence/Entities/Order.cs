using JustPOS.Domain.Enums;

namespace JustPOS.Infrastructure.Persistence.Entities
{
    public class Order : BaseAuditableEntity
    {
        public int OrderNumber { get; set; }

        // No foreign key: an order stays as it is even if its user is deleted
        public Guid UserId { get; set; }
        public string Username { get; set; } = null!;

        public PaymentMethod PaymentMethod { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal? CashReceived { get; set; }
        public decimal? ChangeGiven { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}