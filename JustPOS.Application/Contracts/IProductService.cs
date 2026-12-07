using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request.Product;

namespace JustPOS.Application.Contracts
{
    public interface IProductService
    {
        Task<Result> AddProductAsync(AddProductRequestDto request, string createdBy);

        Task<Result> EditProductAsync(EditProductRequestDto request, string updatedBy);
    }
}
