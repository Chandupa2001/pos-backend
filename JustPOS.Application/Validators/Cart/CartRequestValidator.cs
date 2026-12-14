using JustPOS.Application.DTOs.Request.Cart;
using JustPOS.Application.Validators.Common;

namespace JustPOS.Application.Validators.Cart
{
    public static class CartRequestValidator
    {
        public const int MaxQuantity = 100_000;

        public static string? AddCartItemValidation(AddCartItemRequestDto request)
        {
            return CodeValidator.Validate(request.ProductCode, "Product code", maxLength: 20, pattern: @"^\d+\z")
                ?? (request.DiscountCode is null ? null : CodeValidator.Validate(request.DiscountCode, "Discount code", maxLength: 20))
                ?? (request.Quantity is null ? null : NumberValidator.Validate(request.Quantity, "Quantity", min: 1, max: MaxQuantity, integer: true))
                ?? (request.SellingPrice is null ? null : NumberValidator.Validate(request.SellingPrice, "Selling price"));
        }

        public static string? UpdateQuantityValidation(UpdateCartQuantityRequestDto request)
        {
            return NumberValidator.Validate(request.Quantity, "Quantity", min: 0, max: MaxQuantity, integer: true);
        }
    }
}