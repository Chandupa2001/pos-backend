namespace JustPOS.Application.DTOs.Request.Category
{
    public record EditCategoryRequestDto(
        Guid CategoryId,
        string? Name,
        string? Description);
}