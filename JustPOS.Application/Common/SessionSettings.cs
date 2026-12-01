namespace JustPOS.Application.Common
{
    public class SessionSettings
    {
        public const string SectionName = "Session";

        // A session ends this long after login
        public int ExpiryMinutes { get; set; } = 1440;
    }
}