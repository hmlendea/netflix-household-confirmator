namespace NetflixHouseholdConfirmator.Configuration
{
    public sealed class BotSettings
    {
        public static string SectionName => "botSettings";

        public int PageLoadTimeout { get; set; }
    }
}
