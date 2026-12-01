namespace JustPOS.Application.DTOs.Request
{
    public record ChangeUserPasswordRequestDto(string OldPassword, string NewPassword, string ConfirmPassword);
}
