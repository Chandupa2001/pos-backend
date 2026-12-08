namespace JustPOS.Application.DTOs.Response
{
    public record ProductResponseDto(
        Guid Id,
        string Name,
        string Code,
        string Category,
        string Type,
        int QuantityInStock,
        int MinStock,
        decimal? SellingPrice,
        decimal? CostPrice,
        string? ImageUrl,
        string? ImagePublicId,
        bool IsActive);
}