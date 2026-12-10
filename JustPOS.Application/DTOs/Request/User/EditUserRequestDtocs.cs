namespace JustPOS.Application.DTOs.Request.User
{
    // A null UserId means "my own account". A null field stays unchanged
    public record EditUserRequestDto(
        Guid? UserId,
        string? Name,
        string? Username,
        string? Email,
        string? Role);
}