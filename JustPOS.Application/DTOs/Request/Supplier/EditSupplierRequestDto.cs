namespace JustPOS.Application.DTOs.Request.Supplier
{
    public record EditSupplierRequestDto(
        string Code,
        string? Name,
        string? ContactPerson,
        string? ContactNumber,
        string? Email);
}