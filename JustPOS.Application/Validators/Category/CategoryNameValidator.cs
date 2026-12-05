using System.Text.RegularExpressions;

namespace JustPOS.Application.Validators.Category
{
    public static class CategoryNameValidator
    {
        public static string? Validate(string? categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                return "Category name is required";

            if (categoryName.Length > 50)
                return "Category name must be at most 50 characters";

            if (!Regex.IsMatch(categoryName, @"^[a-zA-Z0-9 _-]+\z"))
                return "Category name contains invalid characters";

            return null;
        }
    }
}