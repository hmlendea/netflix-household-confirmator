using Microsoft.Extensions.Configuration;

namespace NetflixHouseholdConfirmator.Configuration
{
    public sealed class ImapSettings
    {
        public static string SectionName => "imapSettings";

        public string Server { get; set; } = string.Empty;

        public int Port { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        [ConfigurationKeyName("maxEmailAge")]
        public int MaximumEmailAge { get; set; }
    }
}
