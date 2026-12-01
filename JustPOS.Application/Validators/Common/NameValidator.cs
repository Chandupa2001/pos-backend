using System.Text.RegularExpressions;

namespace JustPOS.Application.Validators.Common
{
    public static class NameValidator
    {
        private const string AllowedCharacters = @"^[\p{L}\p{M}\p{Nd}\u200C\u200D .'\u2019-]+\z";

        public static string? Validate(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Name is required";

            if (name.Length > 100)
                return "Name must be at most 100 characters";

            if (!Regex.IsMatch(name, AllowedCharacters))
                return "Name can only contain letters, numbers, spaces, dots, apostrophes, and hyphens";

            return null;
        }
    }
}