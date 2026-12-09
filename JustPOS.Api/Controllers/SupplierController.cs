using JustPOS.Api.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Supplier;
using JustPOS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JustPOS.Api.Controllers
{
    public class SupplierController : ApiControllerBase
    {
        private string ActorId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpPost("add")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> AddSupplierAsync([FromBody] AddSupplierRequestDto request, [FromServices] ISupplierService supplierService)
        {
            var result = await supplierService.AddSupplierAsync(request, ActorId);
            if (result.IsFailure)
                return Failure(result.Error);
            return StatusCode(StatusCodes.Status201Created,
                new ApiResponse(true, "Supplier added successfully"));
        }
    }
}
