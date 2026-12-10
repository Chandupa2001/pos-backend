namespace JustPOS.Application.DTOs.Request.Stock
{
    public record AddStockRequestDto(
        string Code,
        string SupplierCode,
        decimal? TotalPrice,
        DateTime? ReceivedDate,
        string? InvoiceNumber,
        string? Notes,
        IReadOnlyList<AddStockItemRequestDto>? Items);

    public record AddStockItemRequestDto(
        string ProductCode,
        int? QuantityReceived,
        decimal? UnitCost,
        decimal? SellingPrice);
}