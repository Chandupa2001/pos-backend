using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request.Stock;

namespace JustPOS.Application.Contracts
{
    public interface IStockService
    {
        Task<Result> AddStockAsync(AddStockRequestDto request, string createdBy);

        Task<Result> EditStockAsync(EditStockRequestDto request, string updatedBy);
    }
}