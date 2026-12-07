namespace JustPOS.Application.DTOs.Request.Product
{
    public record EditProductRequestDto(
        Guid ProductId,
        string? Name,
        string? Code,
        string? Category,
        string? Type,
        int? MinStock,
        decimal? SellingPrice,
        decimal? CostPrice,
        string? ImageUrl,
        string? ImagePublicId);
}