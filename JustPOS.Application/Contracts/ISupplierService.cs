using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request.Supplier;
using JustPOS.Application.DTOs.Response;

namespace JustPOS.Application.Contracts
{
    public interface ISupplierService
    {
        Task<Result> AddSupplierAsync(AddSupplierRequestDto request, string createdBy);

        Task<Result> EditSupplierAsync(EditSupplierRequestDto request, string updatedBy);

        Task<Result> UpdateSupplierStatusAsync(UpdateSupplierStatusRequestDto request, string updatedBy);

        Task<Result<IReadOnlyList<SupplierResponseDto>>> GetAllAsync();
    }
}
