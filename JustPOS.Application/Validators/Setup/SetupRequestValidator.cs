using JustPOS.Application.DTOs.Request;
using JustPOS.Application.Validators.Common;

namespace JustPOS.Application.Validators.Setup
{
    public static class SetupRequestValidator
    {
        // Returns the first error, or null when the request is valid
        public static string? RegisterFirstAdminValidation(RegisterFirstAdminRequestDto request)
        {
            return NameValidator.Validate(request.Name)
                ?? EmailValidator.Validate(request.Email)
                ?? UsernameValidator.Validate(request.Username)
                ?? PasswordValidator.ValidateNew(request.Password);
        }
    }
}