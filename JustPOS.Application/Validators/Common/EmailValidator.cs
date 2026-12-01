using System.Text.RegularExpressions;

namespace JustPOS.Application.Validators.Common
{
    public static class EmailValidator
    {
        public static string? Validate(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return "A valid email address is required";

            if (email.Length > 256 || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+\z"))
                return "Please enter a valid email address";

            return null;
        }
    }
}