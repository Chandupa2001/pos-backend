namespace JustPOS.Application.DTOs.Request.Discount
{
    public record AddDiscountRequestDto(
        string ProductCode,
        Guid? StockItemId,
        string DiscountType,
        decimal? DiscountValue,
        int? Quantity,
        DateTime? StartDate,
        DateTime? EndDate);
}