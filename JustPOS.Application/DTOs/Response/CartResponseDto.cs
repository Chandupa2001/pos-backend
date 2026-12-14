namespace JustPOS.Application.DTOs.Response
{
    public record CartResponseDto(IReadOnlyList<CartItemResponseDto> Items, decimal TotalPrice);

    // Available is false when the line can no longer be sold as it is.
    // PriceChanged is true when the price is not the one saved in the cart
    public record CartItemResponseDto(
        Guid Id,
        Guid ProductId,
        Guid? StockItemId,
        string ProductCode,
        string Name,
        string Type,
        string? ImageUrl,
        int Quantity,
        decimal OriginalPrice,
        decimal UnitPrice,
        string? DiscountCode,
        string? DiscountType,
        decimal? DiscountValue,
        decimal Subtotal,
        bool Available,
        bool PriceChanged);
}