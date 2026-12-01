using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request;
using JustPOS.Application.DTOs.Response;

namespace JustPOS.Application.Contracts
{
    public interface IAuthService
    {
        Task<Result<LoginResultDto>> LoginAsync(LoginRequestDto request);

        Task LogoutAsync(Guid sessionId);
    }
}