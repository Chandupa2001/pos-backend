namespace JustPOS.Application.DTOs.Request
{
    // There is no role field: the first user is always an admin
    public record RegisterFirstAdminRequestDto(
        string SetupKey,
        string Name,
        string Username,
        string Email,
        string Password);
}