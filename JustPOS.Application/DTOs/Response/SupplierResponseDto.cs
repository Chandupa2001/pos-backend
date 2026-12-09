namespace JustPOS.Application.DTOs.Response
{
    public record SupplierResponseDto(
        Guid Id,
        string Code,
        string Name,
        string? ContactPerson,
        string? ContactNumber,
        string? Email,
        bool IsActive);
}
