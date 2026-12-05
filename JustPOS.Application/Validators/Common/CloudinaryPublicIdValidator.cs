
using System.Text.RegularExpressions;

namespace JustPOS.Application.Validators.Common
{
    public static class CloudinaryPublicIdValidator
    {
        public static string? Validate(
            string? publicId,
            string fieldLabel = "Image public ID",
            int minLength = 1,
            int maxLength = 200,
            string pattern = @"^[a-zA-Z0-9_\-/.]+\z")
        {
            if (string.IsNullOrWhiteSpace(publicId))
                return $"{fieldLabel} is required";

            if (publicId.Length < minLength || publicId.Length > maxLength)
                return $"{fieldLabel} must be between {minLength} and {maxLength} characters";

            if (!Regex.IsMatch(publicId, pattern))
                return $"{fieldLabel} contains invalid characters";

            return null;
        }
    }
}
