using JustPOS.Application.DTOs.Request.Discount;
using JustPOS.Application.DTOs.Request.Product;
using JustPOS.Application.Validators.Common;
using JustPOS.Domain.Enums;

namespace JustPOS.Application.Validators.Discount
{
    public static class DiscountRequestValidator
    {
        public static string? AddDiscountValidation(AddDiscountRequestDto request)
        {
            return CodeValidator.Validate(request.ProductCode, "Product code", maxLength: 20, pattern: @"^\d+\z")
                ?? TermsValidation(request.DiscountType, request.DiscountValue, request.Quantity, request.StartDate, request.EndDate);
        }

        // Checks what was sent, before the discount is read
        public static string? EditDiscountValidation(EditDiscountRequestDto request)
        {
            return CodeValidator.Validate(request.Code, "Discount code", maxLength: 20)
                ?? (request.DiscountType is null ? null : TypeValidation(request.DiscountType));
        }

        public static string? UpdateDiscountStatusValidation(UpdateDiscountStatusRequestDto request)
        {
            return CodeValidator.Validate(request.Code, "Discount code", maxLength: 20)
                ?? StatusValidator.Validate(request.IsActive);
        }

        public static string? GetDiscountsValidation(GetDiscountsRequestDto request)
        {
            if (request.Status is not null
                && !Enum.GetNames<DiscountStatus>().Contains(request.Status, StringComparer.OrdinalIgnoreCase))
            {
                return "Status must be \"scheduled\", \"active\", \"inactive\" or \"expired\"";
            }

            return request.ProductCode is null
                ? null
                : CodeValidator.Validate(request.ProductCode, "Product code", maxLength: 20, pattern: @"^\d+\z");
        }

        public static string? GetDiscountValidation(GetDiscountRequestDto request)
        {
            return CodeValidator.Validate(request.Code, "Discount code", maxLength: 20);
        }

        public static string? DeleteDiscountValidation(DeleteDiscountRequestDto request)
        {
            return CodeValidator.Validate(request.Code, "Discount code", maxLength: 20);
        }

        // The full terms of a discount. An edit checks them after merging with the saved values
        public static string? TermsValidation(string type, decimal? value, int? quantity, DateTime? startDate, DateTime? endDate)
        {
            return TypeValidation(type)
                ?? NumberValidator.Validate(value, "Discount value", min: 0.01m)
                ?? PercentageValidation(type, value)
                ?? NumberValidator.Validate(quantity, "Quantity", min: 1, max: 1_000_000, integer: true)
                ?? DateRangeValidation(startDate, endDate);
        }

        // A date without a time zone is taken as UTC
        public static DateTime ToUtc(DateTime value) =>
            value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : DateTime.SpecifyKind(value, DateTimeKind.Utc);

        private static string? TypeValidation(string? type)
        {
            // Only the names are accepted, never numbers such as "0"
            return Enum.GetNames<DiscountType>().Contains(type, StringComparer.OrdinalIgnoreCase)
                ? null
                : "Discount type must be \"percentage\" or \"fixed\"";
        }

        private static string? PercentageValidation(string type, decimal? value)
        {
            var isPercentage = string.Equals(type, nameof(DiscountType.Percentage), StringComparison.OrdinalIgnoreCase);

            return isPercentage && value > 100 ? "A percentage discount cannot be more than 100" : null;
        }

        private static string? DateRangeValidation(DateTime? startDate, DateTime? endDate)
        {
            if (startDate is null || endDate is null)
                return "Start date and end date are required";

            if (ToUtc(startDate.Value) >= ToUtc(endDate.Value))
                return "Start date must be before end date";

            if (ToUtc(endDate.Value) <= DateTime.UtcNow)
                return "End date must be in the future";

            return null;
        }
    }
}