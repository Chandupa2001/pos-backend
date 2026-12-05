namespace JustPOS.Application.Validators.Category
{
    public static class DescriptionValidator
    {
        public static string? Validate(string? description)
        {
            if (description == null)
                return null;

            if (description.Length > 500)
                return "Description must be at most 500 characters";

            return null;
        }
    }
}