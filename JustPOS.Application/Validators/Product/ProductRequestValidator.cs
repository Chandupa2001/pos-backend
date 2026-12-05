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
    }
}
