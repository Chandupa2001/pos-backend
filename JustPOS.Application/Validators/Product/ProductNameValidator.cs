
namespace JustPOS.Application.Validators.Product
{
    public static class ProductNameValidator
    {
        public static string? Validate(
            string? name,
            string fieldLabel = "Product name",
            int maxLength = 100)
        {
            if (string.IsNullOrWhiteSpace(name))
                return $"{fieldLabel} is required and must be a string";

            if (name.Length > maxLength)
                return $"{fieldLabel} must be at most {maxLength} characters";

            return null;
        }
    }
}
