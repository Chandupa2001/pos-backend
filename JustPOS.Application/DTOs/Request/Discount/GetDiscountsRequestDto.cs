namespace JustPOS.Application.DTOs.Request.Discount
{
    // Every filter is optional
    public record GetDiscountsRequestDto(
        string? Status,
        string? ProductCode,
        Guid? StockItemId);
}