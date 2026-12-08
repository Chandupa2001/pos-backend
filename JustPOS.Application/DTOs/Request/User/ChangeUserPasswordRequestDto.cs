namespace JustPOS.Application.DTOs.Request.User
{
    public record ChangeUserPasswordRequestDto(string OldPassword, string NewPassword, string ConfirmPassword);
}
