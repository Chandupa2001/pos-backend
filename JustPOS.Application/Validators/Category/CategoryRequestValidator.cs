using JustPOS.Application.DTOs.Request.Category;
using JustPOS.Application.Validators.Common;

namespace JustPOS.Application.Validators.Category
{
    public static class CategoryRequestValidator
    {
        public static string? AddCategoryValidation(AddCategoryRequestDto request)
        {
            return CategoryNameValidator.Validate(request.Name)
                ?? DescriptionValidator.Validate(request.Description);
        }

        public static string? EditCategoryValidation(EditCategoryRequestDto request)
        {
            if (request.CategoryId == Guid.Empty)
                return "Category ID is invalid";

            if (request is { Name: null, Description: null })
                return "Nothing to update";

            // Only the fields that were sent are validated
            return (request.Name is null ? null : CategoryNameValidator.Validate(request.Name))
                ?? DescriptionValidator.Validate(request.Description);
        }

        public static string? UpdateCategoryStatusValidation(UpdateCategoryStatusRequestDto request)
        {
            return CategoryNameValidator.Validate(request.CategoryName)
                ?? StatusValidator.Validate(request.Status);
        }

        public static string? DeleteCategoryValidation(DeleteCategoryRequestDto request)
        {
            return CategoryNameValidator.Validate(request.CategoryName);
        }
    }
}
