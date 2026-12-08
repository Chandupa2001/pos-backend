using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request.Product;
using JustPOS.Application.DTOs.Response;

namespace JustPOS.Application.Contracts
{
    public interface IProductService
    {
        Task<Result> AddProductAsync(AddProductRequestDto request, string createdBy);

        Task<Result> EditProductAsync(EditProductRequestDto request, string updatedBy);

        Task<Result> UpdateProductStatusAsync(UpdateProductStatusRequestDto request, string updatedBy);

        Task<Result<IReadOnlyList<ProductResponseDto>>> GetAllAsync();

        Task<Result<IReadOnlyList<CashierProductResponseDto>>> GetAllForCashierAsync();
    }
}
