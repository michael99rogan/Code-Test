using System;
using Ncfe.CodeTest.Abstractions;

namespace Ncfe.CodeTest
{
    /// <summary>
    /// Orchestrates learner retrieval. It deliberately contains NO knowledge of failover,
    /// configuration, clocks or concrete data stores - those concerns live in their own classes.
    /// Its only job is the high level flow:
    ///   1. Caller says learner is archived  -> read from the archive.
    ///   2. Otherwise                        -> read from the (failover-aware) data source.
    ///   3. If that record says the learner is archived -> read from the archive instead.
    /// </summary>
    public class LearnerService : ILearnerService
    {
        private readonly ILearnerArchive _archive;
        private readonly ILearnerDataSource _dataSource;

        /// <param name="archive">Archive store.</param>
        /// <param name="dataSource">Live data source. Failover routing is handled inside it.</param>
        public LearnerService(ILearnerArchive archive, ILearnerDataSource dataSource)
        {
            // Dependencies are injected (Dependency Inversion) and validated up front (fail fast).
            _archive = archive ?? throw new ArgumentNullException(nameof(archive));
            _dataSource = dataSource ?? throw new ArgumentNullException(nameof(dataSource));
        }

        public Learner GetLearner(int learnerId, bool isLearnerArchived)
        {
            // The caller already knows the learner is archived: skip the live data store entirely.
            if (isLearnerArchived)
            {
                return _archive.GetArchivedLearner(learnerId);
            }

            var learnerResponse = _dataSource.GetLearnerResponse(learnerId);

            // The live store can also tell us the learner has since been archived.
            return learnerResponse.IsArchived
                ? _archive.GetArchivedLearner(learnerId)
                : learnerResponse.Learner;
        }
    }
}
