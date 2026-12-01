using System.Text.RegularExpressions;

namespace JustPOS.Application.Validators.Common
{
    public static class CodeValidator
    {
        public static string? Validate(
            string? value,
            string fieldLabel,
            int minLength = 1,
            int maxLength = 60,
            string pattern = @"^[a-zA-Z0-9_-]+\z")
        {
            if (string.IsNullOrWhiteSpace(value))
                return $"{fieldLabel} is required";

            if (value.Length < minLength || value.Length > maxLength)
                return $"{fieldLabel} must be between {minLength} and {maxLength} characters";

            if (!Regex.IsMatch(value, pattern))
                return $"{fieldLabel} contains invalid characters";

            return null;
        }
    }
}