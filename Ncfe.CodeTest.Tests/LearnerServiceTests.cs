using System;
using NUnit.Framework;

namespace Ncfe.CodeTest.Tests
{
    [TestFixture]
    public class LearnerServiceTests
    {
        private FakeLearnerArchive _archive;
        private FakeLearnerDataSource _dataSource;
        private LearnerService _sut;

        [SetUp]
        public void SetUp()
        {
            _archive = new FakeLearnerArchive();
            _dataSource = new FakeLearnerDataSource();
            _sut = new LearnerService(_archive, _dataSource);
        }

        [Test]
        public void GetLearner_WhenCallerSaysArchived_ReturnsArchivedLearner()
        {
            var result = _sut.GetLearner(5, isLearnerArchived: true);

            Assert.AreSame(_archive.LearnerToReturn, result);
        }

        [Test]
        public void GetLearner_WhenCallerSaysArchived_DoesNotQueryLiveDataSource()
        {
            _sut.GetLearner(5, isLearnerArchived: true);

            Assert.IsEmpty(_dataSource.RequestedIds);
        }

        [Test]
        public void GetLearner_WhenCallerSaysArchived_PassesLearnerIdToArchive()
        {
            _sut.GetLearner(5, isLearnerArchived: true);

            CollectionAssert.AreEqual(new[] { 5 }, _archive.RequestedIds);
        }

        [Test]
        public void GetLearner_WhenNotArchived_ReturnsLearnerFromDataSource()
        {
            var live = new Learner { Id = 7, Name = "Live" };
            _dataSource.ResponseToReturn = new LearnerResponse { IsArchived = false, Learner = live };

            var result = _sut.GetLearner(7, isLearnerArchived: false);

            Assert.AreSame(live, result);
        }

        [Test]
        public void GetLearner_WhenNotArchived_PassesLearnerIdToDataSource()
        {
            _dataSource.ResponseToReturn = new LearnerResponse { Learner = new Learner() };

            _sut.GetLearner(7, isLearnerArchived: false);

            CollectionAssert.AreEqual(new[] { 7 }, _dataSource.RequestedIds);
        }

        [Test]
        public void GetLearner_WhenNotArchivedAndRecordIsLive_DoesNotQueryArchive()
        {
            _dataSource.ResponseToReturn = new LearnerResponse { IsArchived = false, Learner = new Learner() };

            _sut.GetLearner(7, isLearnerArchived: false);

            Assert.IsEmpty(_archive.RequestedIds);
        }

        [Test]
        public void GetLearner_WhenDataSourceSaysRecordIsArchived_ReturnsArchivedLearner()
        {
            // The live record flags the learner as archived, so the archive is the source of truth.
            _dataSource.ResponseToReturn = new LearnerResponse
            {
                IsArchived = true,
                Learner = new Learner { Id = 7, Name = "Stale live copy" }
            };

            var result = _sut.GetLearner(7, isLearnerArchived: false);

            Assert.AreSame(_archive.LearnerToReturn, result);
            CollectionAssert.AreEqual(new[] { 7 }, _archive.RequestedIds);
        }

        [Test]
        public void Constructor_WithNullArchive_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new LearnerService(null, _dataSource));
        }

        [Test]
        public void Constructor_WithNullDataSource_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new LearnerService(_archive, null));
        }
    }
}
