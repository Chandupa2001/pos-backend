using JustPOS.Application.DTOs.Response;

namespace JustPOS.Api.Common
{
    public record UsersResponse(bool Success, IReadOnlyList<UserResponseDto> Users);
}