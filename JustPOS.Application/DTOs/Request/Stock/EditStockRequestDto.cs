namespace JustPOS.Application.DTOs.Request.Stock
{
    // The code identifies the receipt. Everything else replaces the saved values
    public record EditStockRequestDto(
        string Code,
        string SupplierCode,
        decimal? TotalPrice,
        DateTime? ReceivedDate,
        string? InvoiceNumber,
        string? Notes,
        IReadOnlyList<EditStockItemRequestDto>? Items);

    // StockItemId is sent for a saved line and left out for a new one
    public record EditStockItemRequestDto(
        Guid? StockItemId,
        string ProductCode,
        int? QuantityReceived,
        decimal? UnitCost,
        decimal? SellingPrice)
        : AddStockItemRequestDto(ProductCode, QuantityReceived, UnitCost, SellingPrice);
}