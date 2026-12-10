using JustPOS.Application.DTOs.Response;

namespace JustPOS.Api.Common
{
    public record StockItemsResponse(bool Success, IReadOnlyList<StockItemResponseDto> Items);
}