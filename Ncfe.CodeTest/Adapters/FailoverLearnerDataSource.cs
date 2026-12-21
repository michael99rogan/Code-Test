using Ncfe.CodeTest.Abstractions;

namespace Ncfe.CodeTest.Adapters
{
    /// <summary>
    /// Adapter exposing the failover store as an <see cref="ILearnerDataSource"/>.
    /// <see cref="FailoverLearnerDataAccess.GetLearnerById"/> is STATIC and its signature is locked,
    /// so it cannot be mocked or injected directly. This thin wrapper is the single place that
    /// touches the static call, keeping the rest of the code base testable.
    /// </summary>
    public class FailoverLearnerDataSource : ILearnerDataSource
    {
        public LearnerResponse GetLearnerResponse(int learnerId)
        {
            return FailoverLearnerDataAccess.GetLearnerById(learnerId);
        }
    }
}
