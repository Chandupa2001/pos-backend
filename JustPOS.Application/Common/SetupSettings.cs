namespace JustPOS.Application.Common
{
    public class SetupSettings
    {
        public const string SectionName = "Setup";

        // First-time setup is switched off while this is empty
        public string? Key { get; set; }
    }
}