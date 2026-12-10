using JustPOS.Application.DTOs.Request.Stock;
using JustPOS.Application.Validators.Common;

namespace JustPOS.Application.Validators.Stock
{
    public static class StockRequestValidator
    {
        private const int MaxItems = 500;

        public static string? AddStockValidation(AddStockRequestDto request)
        {
            return HeaderValidation(request.Code, request.SupplierCode, request.TotalPrice,
                    request.ReceivedDate, request.InvoiceNumber, request.Notes)
                ?? ItemsValidation(request.Items);
        }

        public static string? EditStockValidation(EditStockRequestDto request)
        {
            return HeaderValidation(request.Code, request.SupplierCode, request.TotalPrice,
                    request.ReceivedDate, request.InvoiceNumber, request.Notes)
                ?? ItemsValidation(request.Items)
                ?? RepeatedItemValidation(request.Items!);
        }

        private static string? HeaderValidation(
            string code,
            string supplierCode,
            decimal? totalPrice,
            DateTime? receivedDate,
            string? invoiceNumber,
            string? notes)
        {
            return CodeValidator.Validate(code, "Stock code", maxLength: 20)
                ?? CodeValidator.Validate(supplierCode, "Supplier code", maxLength: 20)
                ?? NumberValidator.Validate(totalPrice, "Total price")
                ?? (receivedDate is null ? "Received date is required" : null)
                ?? (invoiceNumber?.Length > 60 ? "Invoice number must be at most 60 characters" : null)
                ?? (notes?.Length > 1000 ? "Notes must be at most 1000 characters" : null);
        }

        private static string? RepeatedItemValidation(IReadOnlyList<EditStockItemRequestDto> items)
        {
            var ids = items.Where(item => item.StockItemId is not null).Select(item => item.StockItemId).ToList();

            return ids.Distinct().Count() < ids.Count ? "The same stock item is listed twice" : null;
        }

        private static string? ItemsValidation(IReadOnlyList<AddStockItemRequestDto>? items)
        {
            if (items is null || items.Count == 0)
                return "At least one item is required";

            if (items.Count > MaxItems)
                return $"A stock receipt can have at most {MaxItems} items";

            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];
                if (item is null)
                    return $"Item {i + 1} is not valid";

                var error = CodeValidator.Validate(item.ProductCode, "Product code", maxLength: 20, pattern: @"^\d+\z")
                    ?? NumberValidator.Validate(item.QuantityReceived, "Quantity received", min: 1, max: 1_000_000, integer: true)
                    ?? NumberValidator.Validate(item.UnitCost, "Unit cost")
                    ?? NumberValidator.Validate(item.SellingPrice, "Selling price");

                if (error is not null)
                    return $"Item {i + 1}: {error}";
            }

            return null;
        }

        public static string? GetByProductValidation(GetStockByProductRequestDto request)
        {
            return CodeValidator.Validate(request.ProductCode, "Product code", maxLength: 20, pattern: @"^\d+\z");
        }
    }
}