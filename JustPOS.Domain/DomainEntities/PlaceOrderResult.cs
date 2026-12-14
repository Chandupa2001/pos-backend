using JustPOS.Domain.Enums;

namespace JustPOS.Domain.DomainEntities
{
    public record PlaceOrderResult(
        CheckoutFailure? Failure,
        string? ProductName,
        IReadOnlyList<ProductDomain> LowStock)
    {
        public static PlaceOrderResult Failed(CheckoutFailure failure, string? productName = null) =>
            new(failure, productName, []);
    }
}