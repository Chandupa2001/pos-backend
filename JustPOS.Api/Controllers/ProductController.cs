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

        [HttpPost("update-status")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateProductStatusAsync([FromBody] UpdateProductStatusRequestDto request, [FromServices] IProductService productService)
        {
            var result = await productService.UpdateProductStatusAsync(request, ActorId);

            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new ApiResponse(true, "Product status updated successfully"));
        }

        [HttpGet("get-all")]
        [Authorize]
        [ProducesResponseType<ProductsResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync([FromServices] IProductService productService)
        {
            var result = await productService.GetAllAsync();

            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new ProductsResponse(true, result.Value));
        }

        [HttpGet("get-all-cashier")]
        [Authorize]
        [ProducesResponseType<CashierProductsResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllForCashierAsync([FromServices] IProductService productService)
        {
            var result = await productService.GetAllForCashierAsync();

            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new CashierProductsResponse(true, result.Value));
        }

        //TODO: Create a new endpoint to delete a product. It should be a soft delete, meaning the product is not
        //removed from the database but marked as inactive. Product not have any sales traction can delete otherwise
        //return a failure result with an appropriate error message.

        //TODO: Create a new endpoint to delete product image.
    }
}
