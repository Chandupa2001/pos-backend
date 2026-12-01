namespace JustPOS.Application.DTOs.Request
{
    public record RegisterUserRequestDto(
        string Name,
        string Username,
        string Email,
        string Role,
        string Password);
}