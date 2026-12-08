using JustPOS.Application.DTOs.Response;

namespace JustPOS.Api.Common
{
    public record CashierProductsResponse(bool Success, IReadOnlyList<CashierProductResponseDto> Products);
}