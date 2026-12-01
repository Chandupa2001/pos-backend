using JustPOS.Application.DTOs.Response;

namespace JustPOS.Api.Common
{
    public record UserResponse(bool Success, UserResponseDto User);
}