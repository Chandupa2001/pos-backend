using JustPOS.Application.DTOs.Response;

namespace JustPOS.Api.Common
{
    public record DiscountResponse(bool Success, DiscountResponseDto Discount);
}