namespace JustPOS.Application.DTOs.Request.Product
{
    public record UpdateProductStatusRequestDto(string Code, bool? IsActive);
}
