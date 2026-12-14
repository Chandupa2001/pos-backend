using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request.Discount;
using JustPOS.Application.DTOs.Response;

namespace JustPOS.Application.Contracts
{
    public interface IDiscountService
    {
        Task<Result> AddDiscountAsync(AddDiscountRequestDto request, string createdBy);

        Task<Result> EditDiscountAsync(EditDiscountRequestDto request, string updatedBy);

        Task<Result> UpdateDiscountStatusAsync(UpdateDiscountStatusRequestDto request, string updatedBy);

        Task<Result<IReadOnlyList<DiscountResponseDto>>> GetAllAsync(GetDiscountsRequestDto request);

        Task<Result<DiscountResponseDto>> GetByCodeAsync(GetDiscountRequestDto request);

        Task<Result> DeleteDiscountAsync(DeleteDiscountRequestDto request, string deletedBy);
    }
}