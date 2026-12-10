using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request.Discount;

namespace JustPOS.Application.Contracts
{
    public interface IDiscountService
    {
        Task<Result> AddDiscountAsync(AddDiscountRequestDto request, string createdBy);

        Task<Result> EditDiscountAsync(EditDiscountRequestDto request, string updatedBy);
    }
}