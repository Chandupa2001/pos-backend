
namespace JustPOS.Application.Validators.Common
{
    public static class NumberValidator
    {
        public static string? Validate(
            object? value,
            string fieldLabel,
            decimal min = 0,
            decimal max = 1_000_000_000,
            bool integer = false)
        {
            if (value == null)
                return $"{fieldLabel} must be a valid number";

            decimal number;

            try
            {
                if (!decimal.TryParse(
                    Convert.ToString(value),
                    System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out number))
                {
                    return $"{fieldLabel} must be a valid number";
                }
            }
            catch
            {
                return $"{fieldLabel} must be a valid number";
            }

            if (integer && number != decimal.Truncate(number))
                return $"{fieldLabel} must be a whole number";

            if (number < min || number > max)
                return $"{fieldLabel} must be between {min} and {max}";

            return null;
        }
    }
}
