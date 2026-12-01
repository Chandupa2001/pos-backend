using Mapster;

namespace JustPOS.Infrastructure.Mappers
{
    public static class MappingConfig
    {
        public static void Register()
        {
            // Matches names regardless of case, e.g. entity "username" and domain "Username"
            TypeAdapterConfig.GlobalSettings.Default
                .NameMatchingStrategy(NameMatchingStrategy.IgnoreCase);
        }
    }
}