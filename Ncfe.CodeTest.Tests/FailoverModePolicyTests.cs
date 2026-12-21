using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Ncfe.CodeTest.Failover;

namespace Ncfe.CodeTest.Tests
{
    [TestFixture]
    public class FailoverModePolicyTests
    {
        // A fixed "now" keeps every test deterministic.
        private static readonly DateTime Now = new DateTime(2024, 6, 1, 12, 0, 0);

        private FakeFailoverRepository _repository;
        private FakeFailoverSettings _settings;
        private FailoverModePolicy _sut;

        [SetUp]
        public void SetUp()
        {
            _repository = new FakeFailoverRepository();
            _settings = new FakeFailoverSettings { IsFailoverModeEnabled = true };
            _sut = new FailoverModePolicy(_repository, _settings, new FakeClock(Now));
        }

        // Builds n failed-request entries, each the given age old.
        private static List<FailoverEntry> Entries(int count, TimeSpan age)
        {
            return Enumerable.Range(0, count)
                .Select(_ => new FailoverEntry { DateTime = Now - age })
                .ToList();
        }

        [Test]
        public void IsFailoverModeActive_WhenDisabledInConfig_ReturnsFalseEvenWithManyFailures()
        {
            _settings.IsFailoverModeEnabled = false;
            _repository.Entries = Entries(500, TimeSpan.FromMinutes(1));

            Assert.IsFalse(_sut.IsFailoverModeActive());
        }

        [Test]
        public void IsFailoverModeActive_WhenDisabledInConfig_DoesNotQueryRepository()
        {
            _settings.IsFailoverModeEnabled = false;

            _sut.IsFailoverModeActive();

            Assert.AreEqual(0, _repository.CallCount);
        }

        [Test]
        public void IsFailoverModeActive_WithNoFailures_ReturnsFalse()
        {
            Assert.IsFalse(_sut.IsFailoverModeActive());
        }

        [Test]
        public void IsFailoverModeActive_WhenRepositoryReturnsNull_ReturnsFalse()
        {
            _repository.Entries = null;

            Assert.IsFalse(_sut.IsFailoverModeActive());
        }

        [Test]
        public void IsFailoverModeActive_AtExactlyTheThreshold_ReturnsFalse()
        {
            // Original rule is "failedRequests > 100", so exactly 100 must NOT trigger failover.
            _repository.Entries = Entries(100, TimeSpan.FromMinutes(1));

            Assert.IsFalse(_sut.IsFailoverModeActive());
        }

        [Test]
        public void IsFailoverModeActive_OneAboveTheThreshold_ReturnsTrue()
        {
            _repository.Entries = Entries(101, TimeSpan.FromMinutes(1));

            Assert.IsTrue(_sut.IsFailoverModeActive());
        }

        [Test]
        public void IsFailoverModeActive_IgnoresFailuresOlderThanTheWindow()
        {
            // 200 failures, but all 11 minutes old (outside the 10 minute window).
            _repository.Entries = Entries(200, TimeSpan.FromMinutes(11));

            Assert.IsFalse(_sut.IsFailoverModeActive());
        }

        [Test]
        public void IsFailoverModeActive_FailureExactlyOnWindowBoundary_IsNotCounted()
        {
            // Original rule is "entry > now - 10 minutes" (strict), so an entry exactly 10 minutes old is excluded.
            _repository.Entries = Entries(101, TimeSpan.FromMinutes(10));

            Assert.IsFalse(_sut.IsFailoverModeActive());
        }

        [Test]
        public void IsFailoverModeActive_OnlyCountsFailuresInsideTheWindow()
        {
            // 60 recent + 60 old = 120 total, but only 60 count, which is under the threshold.
            var entries = Entries(60, TimeSpan.FromMinutes(2));
            entries.AddRange(Entries(60, TimeSpan.FromMinutes(30)));
            _repository.Entries = entries;

            Assert.IsFalse(_sut.IsFailoverModeActive());
        }

        [Test]
        public void IsFailoverModeActive_UsesConfiguredThreshold()
        {
            _settings.FailedRequestThreshold = 5;
            _repository.Entries = Entries(6, TimeSpan.FromMinutes(1));

            Assert.IsTrue(_sut.IsFailoverModeActive());
        }

        [Test]
        public void IsFailoverModeActive_UsesConfiguredWindow()
        {
            _settings.FailureWindow = TimeSpan.FromMinutes(30);
            // 20 minutes old: outside the default 10 minute window but inside the configured 30.
            _repository.Entries = Entries(101, TimeSpan.FromMinutes(20));

            Assert.IsTrue(_sut.IsFailoverModeActive());
        }

        [Test]
        public void Constructor_WithNullDependency_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new FailoverModePolicy(null, _settings, new FakeClock(Now)));
            Assert.Throws<ArgumentNullException>(() => new FailoverModePolicy(_repository, null, new FakeClock(Now)));
            Assert.Throws<ArgumentNullException>(() => new FailoverModePolicy(_repository, _settings, null));
        }
    }
}
