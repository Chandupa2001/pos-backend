using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request;

namespace JustPOS.Application.Contracts
{
    public interface ISetupService
    {
        Task<bool> IsSetupRequiredAsync();

        Task<Result> RegisterFirstAdminAsync(RegisterFirstAdminRequestDto request);
    }
}