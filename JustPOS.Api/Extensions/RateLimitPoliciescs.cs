namespace JustPOS.Api.Common
{
    // Names of the stricter limits that single endpoints can use
    public static class RateLimitPolicies
    {
        public const string Login = "login";
        public const string ChangePassword = "change-password";

        public const string Setup = "setup";
    }
}