namespace JustPOS.Application.DTOs.Response
{
    public record DiscountResponseDto(
        Guid Id,
        string Code,
        Guid ProductId,
        string ProductCode,
        string ProductName,
        string ProductType,
        Guid? StockItemId,
        string? StockCode,
        string DiscountType,
        decimal DiscountValue,
        int Quantity,
        int RemainingQuantity,
        DateTime StartDate,
        DateTime EndDate,
        bool IsActive,
        string Status,
        DateTime CreatedAt);
}