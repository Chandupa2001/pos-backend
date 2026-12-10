using JustPOS.Application.DTOs.Request.Discount;
using JustPOS.Application.Validators.Common;
using JustPOS.Domain.Enums;

namespace JustPOS.Application.Validators.Discount
{
    public static class DiscountRequestValidator
    {
        public static string? AddDiscountValidation(AddDiscountRequestDto request)
        {
            return CodeValidator.Validate(request.ProductCode, "Product code", maxLength: 20, pattern: @"^\d+\z")
                ?? TypeValidation(request.DiscountType)
                ?? NumberValidator.Validate(request.DiscountValue, "Discount value", min: 0.01m)
                ?? PercentageValidation(request)
                ?? NumberValidator.Validate(request.Quantity, "Quantity", min: 1, max: 1_000_000, integer: true)
                ?? DateRangeValidation(request.StartDate, request.EndDate);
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

        private static string? PercentageValidation(AddDiscountRequestDto request)
        {
            var isPercentage = string.Equals(request.DiscountType, nameof(DiscountType.Percentage), StringComparison.OrdinalIgnoreCase);

            return isPercentage && request.DiscountValue > 100 ? "A percentage discount cannot be more than 100" : null;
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