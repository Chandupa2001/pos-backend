using JustPOS.Application.DTOs.Response;

namespace JustPOS.Api.Common
{
    public record SuppliersResponse(
        bool Success,
        IEnumerable<SupplierResponseDto> Suppliers);
}
