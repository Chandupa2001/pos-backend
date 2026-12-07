using JustPOS.Api.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Product;
using JustPOS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JustPOS.Api.Controllers
{
    public class ProductController : ApiControllerBase
    {
        private string ActorId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpPost("add")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> AddProductAsync([FromBody] AddProductRequestDto request, [FromServices] IProductService productService)
        {
            var result = await productService.AddProductAsync(request, ActorId);

            if (result.IsFailure)
                return Failure(result.Error);

            return StatusCode(StatusCodes.Status201Created,
                new ApiResponse(true, "Product added successfully"));
        }

        [HttpPut("edit")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> EditProductAsync([FromBody] EditProductRequestDto request, [FromServices] IProductService productService)
        {
            var result = await productService.EditProductAsync(request, ActorId);

            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new ApiResponse(true, "Product updated successfully"));
        }
    }
}
