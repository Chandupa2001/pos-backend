using JustPOS.Application.DTOs.Request;
using JustPOS.Application.DTOs.Request.User;
using JustPOS.Application.Validators.Common;

namespace JustPOS.Application.Validators.Users
{
    public static class UserRequestValidator
    {
        // Returns the first error, or null when the request is valid
        public static string? RegisterUserValidation(RegisterUserRequestDto request)
        {
            return NameValidator.Validate(request.Name)
                ?? EmailValidator.Validate(request.Email)
                ?? UsernameValidator.Validate(request.Username)
                ?? RoleValidator.Validate(request.Role)
                ?? PasswordValidator.ValidateNew(request.Password);
        }

        public static string? UpdateStatusValidation(UpdateUserStatusRequestDto request)
        {
            if (request.UserId == Guid.Empty)
                return "User ID is required";

            return StatusValidator.Validate(request.IsActive);
        }

        public static string? EditUserValidation(EditUserRequestDto request)
        {
            if (request.UserId == Guid.Empty)
                return "User ID is invalid";

            if (request is { Name: null, Username: null, Email: null, Role: null })
                return "Nothing to update";

            // Only the fields that were sent are validated
            return (request.Name is null ? null : NameValidator.Validate(request.Name))
                ?? (request.Email is null ? null : EmailValidator.Validate(request.Email))
                ?? (request.Username is null ? null : UsernameValidator.Validate(request.Username))
                ?? (request.Role is null ? null : RoleValidator.Validate(request.Role));
        }

        public static string? DeleteValidation(DeleteUserRequestDto request)
        {
            return request.UserId == Guid.Empty ? "User ID is required" : null;
        }
            
        public static string? ChangePasswordValidation(ChangeUserPasswordRequestDto request)
        {
            // The old password is only checked for presence. It is verified against the hash later
            if (string.IsNullOrWhiteSpace(request.OldPassword))
                return "Old password is required";

            // Strength rules apply to the new password only
            var passwordError = PasswordValidator.ValidateNew(request.NewPassword);
            if (passwordError is not null)
                return passwordError;

            if (request.NewPassword != request.ConfirmPassword)
                return "New passwords do not match";

            if (request.NewPassword == request.OldPassword)
                return "New password must be different from the old password";

            return null;
        }

        public static string? GetByIdValidation(GetUserRequestDto request)
        {
            return request.UserId == Guid.Empty ? "User ID is required" : null;
        }

        public static string? ResetPasswordValidation(ResetUserPasswordRequestDto request)
        {
            if (request.UserId == Guid.Empty)
                return "User ID is required";

            var passwordError = PasswordValidator.ValidateNew(request.NewPassword);
            if (passwordError is not null)
                return passwordError;

            return request.NewPassword != request.ConfirmPassword ? "New passwords do not match" : null;
        }
    }
}