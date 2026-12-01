using System.Security.Claims;
using JustPOS.Api.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace JustPOS.Api.Controllers
{
    public class AuthController(IAuthService authService) : ApiControllerBase
    {
        [HttpPost("login")]
        [EnableRateLimiting(RateLimitPolicies.Login)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequestDto request)
        {
            var result = await authService.LoginAsync(request);

            if (result.IsFailure)
                return Failure(result.Error);

            var login = result.Value;

            var identity = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, login.UserId.ToString()),
                    new Claim(ClaimTypes.Name, login.User.username),
                    new Claim(ClaimTypes.Role, login.User.role),
                    new Claim(ClaimTypes.Sid, login.SessionId.ToString())
                ],
                CookieAuthenticationDefaults.AuthenticationScheme);

            // Ends the session this browser had before, if any
            await EndCurrentSessionAsync();

            await HttpContext.SignInAsync(
                new ClaimsPrincipal(identity),
                new AuthenticationProperties
                {
                    // The browser keeps the cookie until the session ends
                    IsPersistent = true,
                    ExpiresUtc = login.ExpiresAt
                });

            return Ok(new { success = true, user = login.User });
        }

        // Works even when the session has already ended
        [HttpPost("logout")]
        public async Task<IActionResult> LogoutAsync()
        {
            await EndCurrentSessionAsync();
            await HttpContext.SignOutAsync();

            return Ok(new ApiResponse(true, "Logged out successfully"));
        }

        private async Task EndCurrentSessionAsync()
        {
            if (Guid.TryParse(User.FindFirstValue(ClaimTypes.Sid), out var sessionId))
                await authService.LogoutAsync(sessionId);
        }
    }
}