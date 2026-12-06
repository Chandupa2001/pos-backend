using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request.Category;

namespace JustPOS.Application.Contracts
{
    public interface ICategoryService
    {
        Task<Result> AddCategoryAsync(AddCategoryRequestDto request, string createdBy);

        Task<Result> EditCategoryAsync(EditCategoryRequestDto request, string updatedBy);
    }
}
