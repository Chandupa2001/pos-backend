using JustPOS.Application.Common;
using JustPOS.Application.DTOs.Request.Stock;
using JustPOS.Application.DTOs.Response;

namespace JustPOS.Application.Contracts
{
    public interface IStockService
    {
        Task<Result> AddStockAsync(AddStockRequestDto request, string createdBy);

        Task<Result> EditStockAsync(EditStockRequestDto request, string updatedBy);

        Task<Result<IReadOnlyList<StockResponseDto>>> GetAllAsync();

        Task<Result<IReadOnlyList<StockItemResponseDto>>> GetByProductAsync(GetStockByProductRequestDto request);
    }
}