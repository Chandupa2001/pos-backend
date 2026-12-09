using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request.Supplier;

namespace JustPOS.Application.Contracts
{
    public interface ISupplierService
    {
        Task<Result> AddSupplierAsync(AddSupplierRequestDto request, string createdBy);
    }
}
