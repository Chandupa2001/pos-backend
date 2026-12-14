namespace JustPOS.Application.DTOs.Request.Cart
{
    public record AddCartItemRequestDto(
        string ProductCode,
        Guid? StockItemId,
        string? DiscountCode,
        int? Quantity,
        decimal? SellingPrice);
}