using JustPOS.Domain.Enums;

namespace JustPOS.Application.Validators.Common
{
    public static class RoleValidator
    {
        public static string? Validate(string? role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return "Role is required";

            // Compares names only, so numbers such as "0" are rejected
            if (!Enum.GetNames<UserRole>().Contains(role))
                return "Invalid role";

            return null;
        }
    }
}