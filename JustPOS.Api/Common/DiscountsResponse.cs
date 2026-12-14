using JustPOS.Application.DTOs.Response;

namespace JustPOS.Api.Common
{
    public record DiscountsResponse(bool Success, IReadOnlyList<DiscountResponseDto> Discounts);
}