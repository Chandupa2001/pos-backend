namespace JustPOS.Application.DTOs.Response
{
    // What the API shows about a user. It has no password field, so the hash can never leak
    public record UserResponseDto(
        Guid Id,
        string Name,
        string Username,
        string Email,
        string Role,
        bool IsActive,
        DateTime CreatedAt,
        DateTime? LastLoginAt);
}