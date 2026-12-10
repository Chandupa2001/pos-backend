using JustPOS.Api.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Stock;
using JustPOS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JustPOS.Api.Controllers
{
    public class StockController : ApiControllerBase
    {
        private string ActorId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpPost("add")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> AddStockAsync([FromBody] AddStockRequestDto request, [FromServices] IStockService stockService)
        {
            var result = await stockService.AddStockAsync(request, ActorId);
            if (result.IsFailure)
                return Failure(result.Error);
            return StatusCode(StatusCodes.Status201Created,
                new ApiResponse(true, "Stock added successfully"));
        }

        [HttpPut("edit")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> EditStockAsync([FromBody] EditStockRequestDto request, [FromServices] IStockService stockService)
        {
            var result = await stockService.EditStockAsync(request, ActorId);
            if (result.IsFailure)
                return Failure(result.Error);
            return Ok(new ApiResponse(true, "Stock updated successfully"));
        }

        [HttpGet("get-all")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<StocksResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync([FromServices] IStockService stockService)
        {
            var result = await stockService.GetAllAsync();
            if (result.IsFailure)
                return Failure(result.Error);
            return Ok(new StocksResponse(true, result.Value));
        }

        [HttpPost("get-by-product")]
        [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
        [ProducesResponseType<StockItemsResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByProductAsync([FromBody] GetStockByProductRequestDto request, [FromServices] IStockService stockService)
        {
            var result = await stockService.GetByProductAsync(request);
            if (result.IsFailure)
                return Failure(result.Error);
            return Ok(new StockItemsResponse(true, result.Value));
        }
    }
}