using JustPOS.Domain.Enums;

namespace JustPOS.Domain.DomainEntities
{
    public class OrderDomain
    {
        public Guid Id { get; set; }

        // The number printed on the receipt, given by the database
        public int OrderNumber { get; set; }

        public Guid UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public PaymentMethod PaymentMethod { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalDiscount { get; set; }

        // Cash payments only
        public decimal? CashReceived { get; set; }
        public decimal? ChangeGiven { get; set; }

        // Set by the database context, only read back
        public DateTime CreatedAt { get; set; }

        public List<OrderItemDomain> Items { get; set; } = [];
    }
}