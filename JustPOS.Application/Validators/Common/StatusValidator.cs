namespace JustPOS.Application.Validators.Common
{
    public static class StatusValidator
    {
        // Common to users, products, categories and suppliers
        public static string? Validate(bool? isActive)
        {
            return isActive is null ? "Status is required" : null;
        }
    }
}