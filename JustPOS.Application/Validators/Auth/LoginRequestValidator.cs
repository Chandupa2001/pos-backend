using JustPOS.Application.DTOs.Request;
using JustPOS.Application.Validators.Common;

namespace JustPOS.Application.Validators.Auth
{
    public static class LoginRequestValidator
    {
        // Returns the first error, or null when the request is valid
        public static string? Validate(LoginRequestDto request)
        {
            return UsernameValidator.Validate(request.Username)
                ?? PasswordValidator.ValidateRequired(request.Password);
        }
    }
}