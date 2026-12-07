using NUnit.Framework;

using NetflixHouseholdConfirmator.Configuration;

namespace NetflixHouseholdConfirmator.UnitTests.Configuration
{
    [TestFixture]
    public sealed class BotSettingsTests
    {
        [TestCase(-4)]
        [TestCase(0)]
        [TestCase(4)]
        [TestCase(8192)]
        [TestCase(int.MaxValue)]
        public static void GivenAPageLoadTimeout_WhenAssigningIt_ThenTheValueIsRetained(int pageLoadTimeout)
        {
            BotSettings botSettings = new()
            {
                PageLoadTimeout = pageLoadTimeout
            };

            Assert.That(botSettings.PageLoadTimeout, Is.EqualTo(pageLoadTimeout));
        }
    }
}