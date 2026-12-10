namespace JustPOS.Application.DTOs.Request.Supplier
{
    public record AddSupplierRequestDto(
        string Code,
        string Name,
        string? ContactPerson,
        string? ContactNumber,
        string? Email);
}