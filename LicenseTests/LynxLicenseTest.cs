using FHKT.Lynx.License;

namespace LicenseTests
{
    [TestFixture]
    public class Tests
    {
        private DateTimeOffset _now;

        [SetUp]
        public void Setup()
        {
            _now = new DateTimeOffset(2026, 05, 15, 0, 0, 0, TimeSpan.Zero);
        }

        [Test]
        public void ValidLicense_ShouldBeValid()
        {
            var license = new LynxLicense("license.txt", _now);

            Assert.That(license.IsValid, Is.True);
        }

        [Test]
        public void ValidLicense_ShouldBeNotValid()
        {
            var license = new LynxLicense("license.txt", _now);

            Assert.That(license.IsValid, Is.False);
        }

        [Test]
        public void ValidLicense_ShouldNotExpired()
        {
            var license = new LynxLicense("license.txt", _now);

            Assert.That(license.IsExpired, Is.False);
        }

        [Test]
        public void ValidLicense_ShouldBeValidButExpired()
        {
            var license = new LynxLicense("license.txt", _now);

            Assert.That(license.IsValid, Is.True);
            Assert.That(license.IsExpired, Is.True);
        }

        [Test]
        public void ValidLicense_RemainingDaysShouldBeGreaterThanZero()
        {
            var license = new LynxLicense("license.txt", _now);

            Assert.That(license.RemainingDays, Is.GreaterThan(0));
        }
    }
}