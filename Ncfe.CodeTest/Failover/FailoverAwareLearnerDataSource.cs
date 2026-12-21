using System;
using Ncfe.CodeTest.Abstractions;

namespace Ncfe.CodeTest.Failover
{
    /// <summary>
    /// Strategy selector: routes each request to the failover store when the system is in
    /// failover mode, otherwise to the primary (3rd party) store.
    /// Because it is itself an <see cref="ILearnerDataSource"/>, LearnerService does not need to
    /// know failover exists at all (Open/Closed: adding another tier means a new data source /
    /// policy, not an edit to LearnerService).
    /// </summary>
    public class FailoverAwareLearnerDataSource : ILearnerDataSource
    {
        private readonly ILearnerDataSource _primary;
        private readonly ILearnerDataSource _failover;
        private readonly IFailoverModePolicy _failoverModePolicy;

        public FailoverAwareLearnerDataSource(
            ILearnerDataSource primary,
            ILearnerDataSource failover,
            IFailoverModePolicy failoverModePolicy)
        {
            _primary = primary ?? throw new ArgumentNullException(nameof(primary));
            _failover = failover ?? throw new ArgumentNullException(nameof(failover));
            _failoverModePolicy = failoverModePolicy ?? throw new ArgumentNullException(nameof(failoverModePolicy));
        }

        public LearnerResponse GetLearnerResponse(int learnerId)
        {
            var source = _failoverModePolicy.IsFailoverModeActive() ? _failover : _primary;
            return source.GetLearnerResponse(learnerId);
        }
    }
}
