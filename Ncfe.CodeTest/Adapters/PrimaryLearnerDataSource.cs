using Ncfe.CodeTest.Abstractions;

namespace Ncfe.CodeTest.Adapters
{
    /// <summary>
    /// Adapter exposing the 3rd party web service (<see cref="LearnerDataAccess"/>) as an
    /// <see cref="ILearnerDataSource"/>. LearnerDataAccess's signature is locked, so it is wrapped.
    /// </summary>
    public class PrimaryLearnerDataSource : ILearnerDataSource
    {
        private readonly LearnerDataAccess _dataAccess;

        public PrimaryLearnerDataSource(LearnerDataAccess dataAccess)
        {
            _dataAccess = dataAccess ?? throw new System.ArgumentNullException(nameof(dataAccess));
        }

        public LearnerResponse GetLearnerResponse(int learnerId)
        {
            return _dataAccess.LoadLearner(learnerId);
        }
    }
}
