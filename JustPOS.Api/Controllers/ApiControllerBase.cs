using JustPOS.Api.Common;
using JustPOS.Application.Common;
using Microsoft.AspNetCore.Mvc;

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

            return StatusCode(statusCode, new ApiResponse(false, error.Description));
        }
    }
}