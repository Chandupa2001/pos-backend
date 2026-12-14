using JustPOS.Api.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Discount;
using JustPOS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JustPOS.Api.Controllers
{
    public class DiscountController : ApiControllerBase
    {
        private string ActorId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpPost("add")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> AddDiscountAsync([FromBody] AddDiscountRequestDto request, [FromServices] IDiscountService discountService)
        {
            var result = await discountService.AddDiscountAsync(request, ActorId);
            if (result.IsFailure)
                return Failure(result.Error);
            return StatusCode(StatusCodes.Status201Created,
                new ApiResponse(true, "Discount added successfully"));
        }

        [HttpPut("edit")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> EditDiscountAsync([FromBody] EditDiscountRequestDto request, [FromServices] IDiscountService discountService)
        {
            var result = await discountService.EditDiscountAsync(request, ActorId);
            if (result.IsFailure)
                return Failure(result.Error);
            return Ok(new ApiResponse(true, "Discount updated successfully"));
        }

        [HttpPost("update-status")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateDiscountStatusAsync([FromBody] UpdateDiscountStatusRequestDto request, [FromServices] IDiscountService discountService)
        {
            var result = await discountService.UpdateDiscountStatusAsync(request, ActorId);
            if (result.IsFailure)
                return Failure(result.Error);
            return Ok(new ApiResponse(true, "Discount status updated successfully"));
        }

        [HttpGet("get-all")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<DiscountsResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync([FromQuery] GetDiscountsRequestDto request, [FromServices] IDiscountService discountService)
        {
            var result = await discountService.GetAllAsync(request);
            if (result.IsFailure)
                return Failure(result.Error);
            return Ok(new DiscountsResponse(true, result.Value));
        }

        [HttpPost("get")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<DiscountResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByCodeAsync([FromBody] GetDiscountRequestDto request, [FromServices] IDiscountService discountService)
        {
            var result = await discountService.GetByCodeAsync(request);
            if (result.IsFailure)
                return Failure(result.Error);
            return Ok(new DiscountResponse(true, result.Value));
        }

        [HttpPost("delete")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteDiscountAsync([FromBody] DeleteDiscountRequestDto request, [FromServices] IDiscountService discountService)
        {
            var result = await discountService.DeleteDiscountAsync(request, ActorId);
            if (result.IsFailure)
                return Failure(result.Error);
            return Ok(new ApiResponse(true, "Discount deleted successfully"));
        }
    }
}