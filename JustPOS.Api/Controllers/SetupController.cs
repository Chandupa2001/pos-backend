using JustPOS.Api.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace JustPOS.Api.Controllers
{
    // Used before anyone can log in, so these endpoints have no [Authorize]
    public class SetupController(ISetupService setupService) : ApiControllerBase
    {
        [HttpGet("status")]
        [ProducesResponseType<SetupStatusResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStatusAsync()
        {
            var setupRequired = await setupService.IsSetupRequiredAsync();

            return Ok(new SetupStatusResponse(true, setupRequired));
        }

        [HttpPost("register")]
        [EnableRateLimiting(RateLimitPolicies.Setup)]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> RegisterFirstAdminAsync([FromBody] RegisterFirstAdminRequestDto request)
        {
            var result = await setupService.RegisterFirstAdminAsync(request);

            if (result.IsFailure)
                return Failure(result.Error);

            return StatusCode(StatusCodes.Status201Created,
                new ApiResponse(true, "Administrator account created successfully"));
        }
    }
}