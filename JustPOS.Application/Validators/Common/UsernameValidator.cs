using System.Text.RegularExpressions;

namespace JustPOS.Application.Validators.Common
{
    public static class UsernameValidator
    {
        public static string? Validate(string? username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return "Username is required";

            if (username.Length < 3 || username.Length > 30)
                return "Username must be between 3 and 30 characters";

            if (!Regex.IsMatch(username, @"^[a-zA-Z0-9_]+\z"))
                return "Username can only contain letters, numbers, and underscores";

            return null;
        }
    }
}