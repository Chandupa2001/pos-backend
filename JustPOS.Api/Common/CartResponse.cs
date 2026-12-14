using JustPOS.Application.DTOs.Response;

namespace JustPOS.Api.Common
{
    public record CartResponse(bool Success, IReadOnlyList<CartItemResponseDto> Items, decimal TotalPrice);
}