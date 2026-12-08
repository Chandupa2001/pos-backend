using JustPOS.Application.DTOs.Request.Product;
using JustPOS.Application.Validators.Category;
using JustPOS.Application.Validators.Common;

namespace JustPOS.Application.Validators.Product
{
    public static class ProductRequestValidator
    {
        public static string? AddProductValidation(AddProductRequestDto request)
        {
            return ProductNameValidator.Validate(request.Name)
                ?? CodeValidator.Validate(request.Code, "Product code", maxLength: 20, pattern: @"^\d+\z")
                ?? CategoryNameValidator.Validate(request.Category)
                ?? ProductTypeValidator.Validate(request.Type, "Product type")
                ?? (request.MinStock is null ? null : NumberValidator.Validate(request.MinStock, "Minimum stock", integer: true))
                ?? (request.SellingPrice is null ? null : NumberValidator.Validate(request.SellingPrice, "Selling price"))
                ?? (request.CostPrice is null ? null : NumberValidator.Validate(request.CostPrice, "Cost price"))
                ?? (request.ImageUrl is null ? null : ImageUrlValidator.Validate(request.ImageUrl))
                ?? (request.ImagePublicId is null ? null : CloudinaryPublicIdValidator.Validate(request.ImagePublicId));
        }

        public static string? EditProductValidation(EditProductRequestDto request)
        {
            if (request.ProductId == Guid.Empty)
                return "Product ID is invalid";

            if (request is { Name: null, Code: null, Category: null, Type: null, MinStock: null, SellingPrice: null, CostPrice: null, ImageUrl: null, ImagePublicId: null })
                return "Nothing to update";

            return (request.Name is null ? null : ProductNameValidator.Validate(request.Name))
                ?? (request.Code is null ? null : CodeValidator.Validate(request.Code, "Product code", maxLength: 20, pattern: @"^\d+\z"))
                ?? (request.Category is null ? null : CategoryNameValidator.Validate(request.Category))
                ?? (request.Type is null ? null : ProductTypeValidator.Validate(request.Type, "Product type"))
                ?? (request.MinStock is null ? null : NumberValidator.Validate(request.MinStock, "Minimum stock", integer: true))
                ?? (request.SellingPrice is null ? null : NumberValidator.Validate(request.SellingPrice, "Selling price"))
                ?? (request.CostPrice is null ? null : NumberValidator.Validate(request.CostPrice, "Cost price"))
                ?? (string.IsNullOrEmpty(request.ImageUrl) ? null : ImageUrlValidator.Validate(request.ImageUrl))
                ?? (string.IsNullOrEmpty(request.ImagePublicId) ? null : CloudinaryPublicIdValidator.Validate(request.ImagePublicId));
        }

        public static string? UpdateProductStatusValidation(UpdateProductStatusRequestDto request)
        {
            return CodeValidator.Validate(request.Code, "Product code", maxLength: 20, pattern: @"^\d+\z")
                ?? StatusValidator.Validate(request.IsActive);
        }
    }
}
