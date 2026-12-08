namespace JustPOS.Application.DTOs.Request.Category
{
    public record AddCategoryRequestDto(
        string Name,
        string? Description);
}
