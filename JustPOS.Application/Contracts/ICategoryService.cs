using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request.Category;
using JustPOS.Application.DTOs.Response;

namespace JustPOS.Application.Contracts
{
    public interface ICategoryService
    {
        Task<Result> AddCategoryAsync(AddCategoryRequestDto request, string createdBy);

        Task<Result> EditCategoryAsync(EditCategoryRequestDto request, string updatedBy);

        Task<Result> UpdateCategoryStatusAsync(UpdateCategoryStatusRequestDto request, string updatedBy);

        Task<Result> DeleteCategoryAsync(DeleteCategoryRequestDto request, string deletedBy);

        Task<Result<IReadOnlyList<CategoryResponseDto>>> GetAllAsync();
    }
}
