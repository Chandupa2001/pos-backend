using JustPOS.Api.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request;
using JustPOS.Application.DTOs.Request.User;
using JustPOS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace JustPOS.Api.Controllers
{
    public class UserController(IUserService userService) : ApiControllerBase
    {
        // The acting user comes from the verified token, never from the request body
        private string ActorId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpPost("register")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterUserRequestDto request)
        {
            var result = await userService.RegisterAsync(request, ActorId);

            if (result.IsFailure)
                return Failure(result.Error);

            return StatusCode(StatusCodes.Status201Created,
                new ApiResponse(true, "User created successfully"));
        }

        [HttpPost("update-status")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> UpdateStatusAsync([FromBody] UpdateUserStatusRequestDto request)
        {
            var result = await userService.UpdateStatusAsync(request, ActorId);

            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new ApiResponse(true, "User status updated successfully"));
        }

        // Any logged in user may call this. The service decides what they may change
        [HttpPut("edit")]
        [Authorize]
        public async Task<IActionResult> EditAsync([FromBody] EditUserRequestDto request)
        {
            var isAdmin = User.IsInRole(nameof(UserRole.Admin));

            var result = await userService.EditAsync(request, ActorId, isAdmin);

            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new ApiResponse(true, "User updated successfully"));
        }

        [HttpPost("delete")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> DeleteAsync([FromBody] DeleteUserRequestDto request)
        {
            var result = await userService.DeleteAsync(request, ActorId);

            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new ApiResponse(true, "User deleted successfully"));
        }

        [HttpPost("change-password")]
        [EnableRateLimiting(RateLimitPolicies.ChangePassword)]
        [Authorize]
        public async Task<IActionResult> ChangePasswordAsync([FromBody] ChangeUserPasswordRequestDto request)
        {
            var sessionId = Guid.Parse(User.FindFirstValue(ClaimTypes.Sid)!);

            var result = await userService.ChangePasswordAsync(request, ActorId, sessionId);

            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new ApiResponse(true, "Password changed successfully"));
        }

        [HttpGet("get")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        [ProducesResponseType<UsersResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await userService.GetAllAsync();

            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new UsersResponse(true, result.Value));
        }

        [HttpPost("getById")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUserById([FromBody] GetUserRequestDto request)
        {
            var result = await userService.GetUserById(request);

            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new UserResponse(true, result.Value));
        }

        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMeAsync()
        {
            var result = await userService.GetUserById(new GetUserRequestDto(Guid.Parse(ActorId)));

            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new UserResponse(true, result.Value));
        }

        [HttpPost("reset-password")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> ResetPasswordAsync([FromBody] ResetUserPasswordRequestDto request)
        {
            var result = await userService.ResetPasswordAsync(request, ActorId);

            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new ApiResponse(true, "Password reset successfully"));
        }
    }
}   