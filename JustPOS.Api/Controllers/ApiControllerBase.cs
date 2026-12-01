using JustPOS.Api.Common;
using JustPOS.Application.Common;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JustPOS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        // The only place where an error type becomes an HTTP status code
        protected IActionResult Failure(Error error)
        {
            var statusCode = error.Type switch
            {
                ErrorType.Validation or ErrorType.BadRequest => StatusCodes.Status400BadRequest,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError
            };

            // Every rejected request is logged here, so services only log successes
            var logger = HttpContext.RequestServices.GetRequiredService<ILogger<ApiControllerBase>>();
            logger.LogWarning(
                "Request rejected: {ErrorCode} on {Path} by {ActorId}",
                error.Code,
                Request.Path,
                User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous");

            return StatusCode(statusCode, new ApiResponse(false, error.Description));
        }
    }
}