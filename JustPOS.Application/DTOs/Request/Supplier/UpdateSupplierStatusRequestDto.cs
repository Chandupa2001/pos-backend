namespace JustPOS.Application.DTOs.Request.Supplier
{
    public record UpdateSupplierStatusRequestDto(
        string Code,
        bool? IsActive);
}
