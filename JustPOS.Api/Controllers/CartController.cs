using JustPOS.Api.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Cart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JustPOS.Api.Controllers
{
    public class CartController : ApiControllerBase
    {
        // The cart always belongs to the logged in user, never to a name sent by the client
        private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost("add")]
        [Authorize]
        [ProducesResponseType<AddCartItemResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> AddAsync([FromBody] AddCartItemRequestDto request, [FromServices] ICartService cartService)
        {
            var result = await cartService.AddAsync(request, UserId);
            if (result.IsFailure)
                return Failure(result.Error);

            var message = result.Value
                ? "Product added to cart. The price has changed since it was loaded"
                : "Product added to cart";

            return Ok(new AddCartItemResponse(true, message, result.Value));
        }

        [HttpGet("get")]
        [Authorize]
        [ProducesResponseType<CartResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAsync([FromServices] ICartService cartService)
        {
            var result = await cartService.GetAsync(UserId);
            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new CartResponse(true, result.Value.Items, result.Value.TotalPrice));
        }

        [HttpPost("remove")]
        [Authorize]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> RemoveAsync([FromBody] RemoveCartItemRequestDto request, [FromServices] ICartService cartService)
        {
            var result = await cartService.RemoveAsync(request, UserId);
            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new ApiResponse(true, "Product removed from cart"));
        }

        [HttpPut("update-quantity")]
        [Authorize]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateQuantityAsync([FromBody] UpdateCartQuantityRequestDto request, [FromServices] ICartService cartService)
        {
            var result = await cartService.UpdateQuantityAsync(request, UserId);
            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new ApiResponse(true, "Cart updated successfully"));
        }

        [HttpPut("clear")]
        [Authorize]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> ClearAsync([FromServices] ICartService cartService)
        {
            var result = await cartService.ClearAsync(UserId);
            if (result.IsFailure)
                return Failure(result.Error);

            var message = result.Value ? "Cart cleared successfully" : "Cart already empty";

            return Ok(new ApiResponse(true, message));
        }
    }
}