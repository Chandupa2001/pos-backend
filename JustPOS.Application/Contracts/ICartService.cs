using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request.Cart;
using JustPOS.Application.DTOs.Response;

namespace JustPOS.Application.Contracts
{
    public interface ICartService
    {
        // The value is true when the price differs from the one the cashier saw
        Task<Result<bool>> AddAsync(AddCartItemRequestDto request, Guid userId);

        Task<Result<CartResponseDto>> GetAsync(Guid userId);

        Task<Result> RemoveAsync(RemoveCartItemRequestDto request, Guid userId);

        Task<Result> UpdateQuantityAsync(UpdateCartQuantityRequestDto request, Guid userId);

        Task<Result<bool>> ClearAsync(Guid userId);
    }
}