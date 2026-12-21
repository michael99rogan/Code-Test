using System;
using System.Collections.Specialized;
using NUnit.Framework;
using Ncfe.CodeTest.Failover;

namespace Ncfe.CodeTest.Tests
{
    [TestFixture]
    public class AppConfigFailoverSettingsTests
    {
        private static AppConfigFailoverSettings With(string key, string value)
        {
            return new AppConfigFailoverSettings(new NameValueCollection { { key, value } });
        }

        [Test]
        public void Defaults_MatchTheOriginalHardCodedValues()
        {
            var sut = new AppConfigFailoverSettings(new NameValueCollection());

            Assert.IsFalse(sut.IsFailoverModeEnabled);
            Assert.AreEqual(100, sut.FailedRequestThreshold);
            Assert.AreEqual(TimeSpan.FromMinutes(10), sut.FailureWindow);
        }

        // The original code accepted "true" and "True"; parsing is now case-insensitive.
        [TestCase("true")]
        [TestCase("True")]
        [TestCase("TRUE")]
        public void IsFailoverModeEnabled_TrueValues_ReturnTrue(string value)
        {
            Assert.IsTrue(With(AppConfigFailoverSettings.EnabledKey, value).IsFailoverModeEnabled);
        }

        [TestCase("false")]
        [TestCase("False")]
        [TestCase("")]
        [TestCase("yes")]
        [TestCase("garbage")]
        public void IsFailoverModeEnabled_FalseOrInvalidValues_ReturnFalse(string value)
        {
            Assert.IsFalse(With(AppConfigFailoverSettings.EnabledKey, value).IsFailoverModeEnabled);
        }

        [Test]
        public void FailedRequestThreshold_ReadsConfiguredValue()
        {
            Assert.AreEqual(25, With(AppConfigFailoverSettings.ThresholdKey, "25").FailedRequestThreshold);
        }

        [TestCase("abc")]
        [TestCase("0")]
        [TestCase("-5")]
        [TestCase("")]
        public void FailedRequestThreshold_InvalidValue_FallsBackToDefault(string value)
        {
            Assert.AreEqual(100, With(AppConfigFailoverSettings.ThresholdKey, value).FailedRequestThreshold);
        }

        [Test]
        public void FailureWindow_ReadsConfiguredMinutes()
        {
            Assert.AreEqual(TimeSpan.FromMinutes(30), With(AppConfigFailoverSettings.WindowMinutesKey, "30").FailureWindow);
        }

        [TestCase("abc")]
        [TestCase("0")]
        [TestCase("-1")]
        public void FailureWindow_InvalidValue_FallsBackToDefault(string value)
        {
            Assert.AreEqual(TimeSpan.FromMinutes(10), With(AppConfigFailoverSettings.WindowMinutesKey, value).FailureWindow);
        }

        [Test]
        public void Constructor_WithNull_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new AppConfigFailoverSettings(null));
        }
    }
}
