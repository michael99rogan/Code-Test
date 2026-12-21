using Ncfe.CodeTest.Abstractions;

namespace Ncfe.CodeTest.Adapters
{
    /// <summary>
    /// Adapter exposing the existing <see cref="ArchivedDataService"/> as an <see cref="ILearnerArchive"/>.
    /// ArchivedDataService's signature must not change, so we wrap it instead of modifying it.
    /// </summary>
    public class ArchivedLearnerAdapter : ILearnerArchive
    {
        private readonly ArchivedDataService _archivedDataService;

        public ArchivedLearnerAdapter(ArchivedDataService archivedDataService)
        {
            _archivedDataService = archivedDataService ?? throw new System.ArgumentNullException(nameof(archivedDataService));
        }

        public Learner GetArchivedLearner(int learnerId)
        {
            return _archivedDataService.GetArchivedLearner(learnerId);
        }
    }
}
