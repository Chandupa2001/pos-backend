using JustPOS.Application.DTOs.Response;

namespace JustPOS.Api.Common
{
    public record ProductsResponse(bool Success, IReadOnlyList<ProductResponseDto> Products);
}