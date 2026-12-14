namespace JustPOS.Application.DTOs.Request.Discount
{
    public record EditDiscountRequestDto(
        string Code,
        string? DiscountType,
        decimal? DiscountValue,
        int? Quantity,
        DateTime? StartDate,
        DateTime? EndDate);
}