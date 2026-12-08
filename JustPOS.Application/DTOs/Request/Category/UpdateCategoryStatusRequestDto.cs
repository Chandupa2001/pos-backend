namespace JustPOS.Application.DTOs.Request.Category
{
    public record UpdateCategoryStatusRequestDto(string CategoryName, bool? Status);
}
