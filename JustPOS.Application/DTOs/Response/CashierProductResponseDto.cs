namespace JustPOS.Application.DTOs.Response
{
    // One sellable line on the cashier screen. It has no cost price
    public record CashierProductResponseDto(
        Guid ProductId,
        string Name,
        string Code,
        string Category,
        string? ImageUrl,
        string Type,
        decimal SellingPrice,
        decimal OriginalPrice,
        string? DiscountId,
        CashierDiscountDto? Discount,
        IReadOnlyList<CashierStockItemDto> StockItems,
        int? QuantityAvailable,
        int MinStock);

    public record CashierDiscountDto(string DiscountId, string DiscountType, decimal DiscountValue);

    public record CashierStockItemDto(Guid StockItemId, int QuantityAvailable);
}