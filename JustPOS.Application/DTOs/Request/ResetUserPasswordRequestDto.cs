namespace JustPOS.Application.DTOs.Request
{
    public record ResetUserPasswordRequestDto(Guid UserId, string NewPassword, string ConfirmPassword);
}