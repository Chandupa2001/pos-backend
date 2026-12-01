using System.Text.RegularExpressions;

namespace JustPOS.Application.Validators.Common
{
    public static class PasswordValidator
    {
        // Used by login: only checks that a password was sent
        public static string? ValidateRequired(string? password)
        {
            return string.IsNullOrWhiteSpace(password) ? "Password is required" : null;
        }

        // Used when a password is being set: checks strength
        public static string? ValidateNew(string? password)
        {
            if (string.IsNullOrEmpty(password))
                return "Password is required";

            if (password.Length < 8)
                return "Password must be at least 8 characters long";

            if (!Regex.IsMatch(password, "[A-Z]"))
                return "Password must contain at least one uppercase letter";

            if (!Regex.IsMatch(password, "[a-z]"))
                return "Password must contain at least one lowercase letter";

            if (!Regex.IsMatch(password, "[0-9]"))
                return "Password must contain at least one number";

            if (!Regex.IsMatch(password, @"[!@#$%^&*(),.?"":{}|<>]"))
                return "Password must contain at least one special character";

            return null;
        }
    }
}