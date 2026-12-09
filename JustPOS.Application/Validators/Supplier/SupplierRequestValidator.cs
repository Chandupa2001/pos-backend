using JustPOS.Application.DTOs.Request.Supplier;
using JustPOS.Application.Validators.Common;
using JustPOS.Application.Validators.Product;

namespace JustPOS.Application.Validators.Supplier
{
    public static class SupplierRequestValidator
    {
        public static string? AddSupplierValidation(AddSupplierRequestDto request)
        {
            return CodeValidator.Validate(request.Code, "Supplier code", maxLength: 20)
                ?? ProductNameValidator.Validate(request.Name, "Supplier name")
                // The contact details are optional, an empty value means "not given"
                ?? Optional(request.ContactPerson, value => ProductNameValidator.Validate(value, "Contact person"))
                ?? Optional(request.ContactNumber, ContactNumberValidator.Validate)
                ?? Optional(request.Email, EmailValidator.Validate);
        }

        public static string? EditSupplierValidation(EditSupplierRequestDto request)
        {
            return CodeValidator.Validate(request.Code, "Supplier code", maxLength: 20)
                ?? (request.Name is null ? null : ProductNameValidator.Validate(request.Name, "Supplier name"))
                // An empty contact detail is allowed, it clears the saved value
                ?? Optional(request.ContactPerson, value => ProductNameValidator.Validate(value, "Contact person"))
                ?? Optional(request.ContactNumber, ContactNumberValidator.Validate)
                ?? Optional(request.Email, EmailValidator.Validate);
        }

        public static string? UpdateSupplierStatusValidation(UpdateSupplierStatusRequestDto request)
        {
            return CodeValidator.Validate(request.Code, "Supplier code", maxLength: 20)
                ?? StatusValidator.Validate(request.IsActive);
        }

        private static string? Optional(string? value, Func<string, string?> validate)
        {
            return string.IsNullOrWhiteSpace(value) ? null : validate(value);
        }
    }
}