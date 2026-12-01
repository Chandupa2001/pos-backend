namespace JustPOS.Application.DTOs.Request
{
    public record UpdateUserStatusRequestDto(Guid UserId, bool? IsActive);
}
