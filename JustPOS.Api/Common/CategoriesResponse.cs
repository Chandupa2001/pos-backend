using JustPOS.Application.DTOs.Response;

namespace JustPOS.Api.Common
{
    public record CategoriesResponse(bool Success, IReadOnlyList<CategoryResponseDto> Categories);
}
