namespace JustPOS.Application.DTOs.Response
{
    public record CategoryResponseDto(Guid Id, string Name, string? Description, bool IsActive);
}