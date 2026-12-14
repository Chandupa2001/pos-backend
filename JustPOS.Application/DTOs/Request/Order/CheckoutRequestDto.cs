namespace JustPOS.Application.DTOs.Request.Order
{
    public record CheckoutRequestDto(string PaymentMethod, decimal? CashReceived);
}