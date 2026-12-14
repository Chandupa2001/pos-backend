namespace JustPOS.Application.DTOs.Request.Discount
{
    public record UpdateDiscountStatusRequestDto(string Code, bool? IsActive);
}