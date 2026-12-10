namespace JustPOS.Application.DTOs.Response
{
    public record StockResponseDto(
        Guid Id,
        string Code,
        string SupplierCode,
        string SupplierName,
        decimal TotalPrice,
        DateTime ReceivedDate,
        string? InvoiceNumber,
        string? Notes,
        string? AddedBy,
        DateTime CreatedAt,
        IReadOnlyList<StockItemResponseDto> Items);

    public record StockItemResponseDto(
        Guid StockItemId,
        string StockCode,
        Guid ProductId,
        string ProductCode,
        string ProductName,
        int QuantityReceived,
        int QuantityRemaining,
        decimal UnitCost,
        decimal SellingPrice,
        decimal TotalCost,
        DateTime CreatedAt);
}