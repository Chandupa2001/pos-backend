using System.Text.RegularExpressions;

namespace JustPOS.Application.Validators.Common
{
    public static class ContactNumberValidator
    {
        public static string? Validate(string? contactNumber)
        {
            if (string.IsNullOrWhiteSpace(contactNumber))
                return "Contact number is required";

            if (contactNumber.Length < 7 || contactNumber.Length > 20)
                return "Contact number must be between 7 and 20 characters";

            if (!Regex.IsMatch(contactNumber, @"^[0-9+\-()\s]+\z"))
                return "Contact number contains invalid characters";

            return null;
        }
    }
}