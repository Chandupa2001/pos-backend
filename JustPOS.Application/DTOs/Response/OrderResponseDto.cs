namespace JustPOS.Application.DTOs.Response
{
    public record OrderResponseDto(
        Guid Id,
        int OrderNumber,
        string Username,
        string PaymentMethod,
        decimal TotalAmount,
        decimal TotalDiscount,
        decimal? CashReceived,
        decimal? ChangeGiven,
        DateTime CreatedAt,
        IReadOnlyList<OrderItemResponseDto> Items);

    // No unit cost: cashiers see this response
    public record OrderItemResponseDto(
        Guid ProductId,
        Guid? StockItemId,
        string ProductCode,
        string ProductName,
        string ProductType,
        int Quantity,
        decimal OriginalPrice,
        decimal UnitPrice,
        string? DiscountCode,
        string? DiscountType,
        decimal? DiscountValue,
        decimal Subtotal);
}