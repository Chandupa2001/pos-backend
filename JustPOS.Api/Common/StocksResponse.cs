using JustPOS.Application.DTOs.Response;

namespace JustPOS.Api.Common
{
    public record StocksResponse(bool Success, IReadOnlyList<StockResponseDto> Stocks);
}