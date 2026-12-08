using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request;
using JustPOS.Application.DTOs.Request.User;
using JustPOS.Application.DTOs.Response;

namespace JustPOS.Application.Contracts
{
    public interface IUserService
    {
        Task<Result> RegisterAsync(RegisterUserRequestDto request, string createdBy);

        Task<Result> UpdateStatusAsync(UpdateUserStatusRequestDto request, string updatedBy);

        Task<Result> EditAsync(EditUserRequestDto request, string actorId, bool actorIsAdmin);

        Task<Result> DeleteAsync(DeleteUserRequestDto request, string updatedBy);

        Task<Result> ChangePasswordAsync(ChangeUserPasswordRequestDto request, string userId, Guid currentSessionId);

        Task<Result<IReadOnlyList<UserResponseDto>>> GetAllAsync();

        Task<Result<UserResponseDto>> GetUserById(GetUserRequestDto request);

        Task<Result> ResetPasswordAsync(ResetUserPasswordRequestDto request, string actorId);
    }
}