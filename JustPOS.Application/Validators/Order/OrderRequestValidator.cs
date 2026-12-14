using JustPOS.Application.DTOs.Request.Order;
using JustPOS.Application.Validators.Common;
using JustPOS.Domain.Enums;

namespace JustPOS.Application.Validators.Order
{
    public static class OrderRequestValidator
    {
        public static string? CheckoutValidation(CheckoutRequestDto request)
        {
            // Only the names are accepted, never numbers such as "0"
            if (!Enum.GetNames<PaymentMethod>().Contains(request.PaymentMethod, StringComparer.OrdinalIgnoreCase))
                return "Payment method must be \"cash\" or \"card\"";

            var isCash = string.Equals(request.PaymentMethod, nameof(PaymentMethod.Cash), StringComparison.OrdinalIgnoreCase);

            return isCash ? NumberValidator.Validate(request.CashReceived, "Cash received") : null;
        }
    }
}