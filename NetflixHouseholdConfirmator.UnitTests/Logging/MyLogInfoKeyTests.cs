using NUnit.Framework;

using NetflixHouseholdConfirmator.Logging;

namespace NetflixHouseholdConfirmator.UnitTests.Logging
{
    [TestFixture]
    public sealed class MyLogInfoKeyTests
    {
        [Test]
        public static void GivenTheServerKey_WhenRetrievingIt_ThenItsNameIsServer()
            => Assert.That(
                MyLogInfoKey.Server.Name,
                Is.EqualTo(nameof(MyLogInfoKey.Server)));

        [Test]
        public static void GivenThePortKey_WhenRetrievingIt_ThenItsNameIsPort()
            => Assert.That(
                MyLogInfoKey.Port.Name,
                Is.EqualTo(nameof(MyLogInfoKey.Port)));

        [Test]
        public static void GivenTheUsernameKey_WhenRetrievingIt_ThenItsNameIsUsername()
            => Assert.That(
                MyLogInfoKey.Username.Name,
                Is.EqualTo(nameof(MyLogInfoKey.Username)));

        [Test]
        public static void GivenThePasswordKey_WhenRetrievingIt_ThenItsNameIsPassword()
            => Assert.That(
                MyLogInfoKey.Password.Name,
                Is.EqualTo(nameof(MyLogInfoKey.Password)));

        [Test]
        public static void GivenThePasswordKey_WhenInspectingIt_ThenItIsMarkedSensitive()
            => Assert.That(
                MyLogInfoKey.Password.IsSensitive,
                Is.Not.EqualTo(MyLogInfoKey.Server.IsSensitive));

        [Test]
        public static void GivenTheMaximumAgeKey_WhenRetrievingIt_ThenItsNameIsMaximumAge()
            => Assert.That(
                MyLogInfoKey.MaximumAge.Name,
                Is.EqualTo(nameof(MyLogInfoKey.MaximumAge)));
    }
}