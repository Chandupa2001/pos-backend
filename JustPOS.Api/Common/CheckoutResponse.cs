using JustPOS.Application.DTOs.Response;

namespace JustPOS.Api.Common
{
    public record CheckoutResponse(bool Success, string Message, OrderResponseDto Order);
}