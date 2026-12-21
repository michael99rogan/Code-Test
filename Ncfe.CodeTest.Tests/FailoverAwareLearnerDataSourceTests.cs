using System;
using NUnit.Framework;
using Ncfe.CodeTest.Failover;

namespace Ncfe.CodeTest.Tests
{
    [TestFixture]
    public class FailoverAwareLearnerDataSourceTests
    {
        private FakeLearnerDataSource _primary;
        private FakeLearnerDataSource _failover;
        private FakeFailoverModePolicy _policy;
        private FailoverAwareLearnerDataSource _sut;

        [SetUp]
        public void SetUp()
        {
            _primary = new FakeLearnerDataSource { ResponseToReturn = new LearnerResponse() };
            _failover = new FakeLearnerDataSource { ResponseToReturn = new LearnerResponse() };
            _policy = new FakeFailoverModePolicy();
            _sut = new FailoverAwareLearnerDataSource(_primary, _failover, _policy);
        }

        [Test]
        public void GetLearnerResponse_WhenNotInFailoverMode_UsesPrimaryOnly()
        {
            _policy.Active = false;

            var result = _sut.GetLearnerResponse(3);

            Assert.AreSame(_primary.ResponseToReturn, result);
            CollectionAssert.AreEqual(new[] { 3 }, _primary.RequestedIds);
            Assert.IsEmpty(_failover.RequestedIds);
        }

        [Test]
        public void GetLearnerResponse_WhenInFailoverMode_UsesFailoverOnly()
        {
            _policy.Active = true;

            var result = _sut.GetLearnerResponse(3);

            Assert.AreSame(_failover.ResponseToReturn, result);
            CollectionAssert.AreEqual(new[] { 3 }, _failover.RequestedIds);
            Assert.IsEmpty(_primary.RequestedIds);
        }

        [Test]
        public void Constructor_WithNullDependency_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new FailoverAwareLearnerDataSource(null, _failover, _policy));
            Assert.Throws<ArgumentNullException>(() => new FailoverAwareLearnerDataSource(_primary, null, _policy));
            Assert.Throws<ArgumentNullException>(() => new FailoverAwareLearnerDataSource(_primary, _failover, null));
        }
    }
}
