using JustPOS.Application.DTOs.Response;

namespace JustPOS.Api.Common
{
    public record OrdersResponse(bool Success, IReadOnlyList<OrderResponseDto> Orders);
}