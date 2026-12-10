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

        [HttpPut("edit")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> EditSupplierAsync([FromBody] EditSupplierRequestDto request, [FromServices] ISupplierService supplierService)
        {
            var result = await supplierService.EditSupplierAsync(request, ActorId);
            if (result.IsFailure)
                return Failure(result.Error);
            return Ok(new ApiResponse(true, "Supplier updated successfully"));
        }

        [HttpPost("update-status")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateSupplierStatusAsync([FromBody] UpdateSupplierStatusRequestDto request, [FromServices] ISupplierService supplierService)
        {
            var result = await supplierService.UpdateSupplierStatusAsync(request, ActorId);
            if (result.IsFailure)
                return Failure(result.Error);
            return Ok(new ApiResponse(true, "Supplier status updated successfully"));
        }

        [HttpGet("get-all")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<SuppliersResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync([FromServices] ISupplierService supplierService)
        {
            var result = await supplierService.GetAllAsync();
            if (result.IsFailure)
                return Failure(result.Error);
            return Ok(new SuppliersResponse(true, result.Value));
        }

        // TODO: Create a new endpoint to delete a supplier. It should be a soft delete, meaning the supplier
        // is marked as inactive but not removed from the database. Delete should only be allowed if the supplier
        // has no products associated with it. If the supplier has products, return a failure result with an appropriate
        // error message.
    }
}
