namespace JustPOS.Application.DTOs.Request.User
{
    public record UpdateUserStatusRequestDto(Guid UserId, bool? IsActive);
}
