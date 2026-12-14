using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request.Order;
using JustPOS.Application.DTOs.Response;

namespace JustPOS.Application.Contracts
{
    public interface IOrderService
    {
        Task<Result<OrderResponseDto>> CheckoutAsync(CheckoutRequestDto request, Guid userId, string username);

        Task<Result<IReadOnlyList<OrderResponseDto>>> GetAllAsync();
    }
}