using JustPOS.Api.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Category;
using JustPOS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JustPOS.Api.Controllers
{
    public class CategoryController : ApiControllerBase
    {
        private string ActorId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpPost("add")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> AddCategoryAsync([FromBody] AddCategoryRequestDto request, [FromServices] ICategoryService categoryService)
        {
            var result = await categoryService.AddCategoryAsync(request, ActorId);
            if (result.IsFailure)
                return Failure(result.Error);
            return StatusCode(StatusCodes.Status201Created,
                new ApiResponse(true, "Category added successfully"));
        }

        [HttpPut("edit")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> EditCategoryAsync([FromBody] EditCategoryRequestDto request, [FromServices] ICategoryService categoryService)
        {
            var result = await categoryService.EditCategoryAsync(request, ActorId);

            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new ApiResponse(true, "Category updated successfully"));
        }
    }
}
