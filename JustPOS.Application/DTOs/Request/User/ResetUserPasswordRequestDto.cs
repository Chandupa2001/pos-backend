namespace JustPOS.Application.DTOs.Request.User
{
    public record ResetUserPasswordRequestDto(Guid UserId, string NewPassword, string ConfirmPassword);
}