using JustPOS.Application.DTOs.Request.Category;

namespace JustPOS.Application.Validators.Category
{
    public static class CategoryRequestValidator
    {
        public static string? AddCategoryValidation(AddCategoryRequestDto request)
        {
            return CategoryNameValidator.Validate(request.Name)
                ?? DescriptionValidator.Validate(request.Description);
        }
    }
}
