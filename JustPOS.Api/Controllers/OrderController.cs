using JustPOS.Api.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Order;
using JustPOS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JustPOS.Api.Controllers
{
    public class OrderController : ApiControllerBase
    {
        private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private string Username => User.FindFirstValue(ClaimTypes.Name)!;

        [HttpPost("checkout")]
        [Authorize]
        [ProducesResponseType<CheckoutResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> CheckoutAsync([FromBody] CheckoutRequestDto request, [FromServices] IOrderService orderService)
        {
            var result = await orderService.CheckoutAsync(request, UserId, Username);
            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new CheckoutResponse(true, "Order placed successfully", result.Value));
        }

        [HttpGet("getAll")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<OrdersResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync([FromServices] IOrderService orderService)
        {
            var result = await orderService.GetAllAsync();
            if (result.IsFailure)
                return Failure(result.Error);

            return Ok(new OrdersResponse(true, result.Value));
        }
    }
}