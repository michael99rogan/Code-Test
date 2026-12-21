namespace Ncfe.CodeTest.Abstractions
{
    /// <summary>
    /// Public contract for retrieving learners. Consumers should depend on this interface
    /// rather than the concrete <see cref="LearnerService"/> so they can be unit tested too.
    /// </summary>
    public interface ILearnerService
    {
        /// <summary>Retrieves a learner, from the archive or the live/failover store as appropriate.</summary>
        /// <param name="learnerId">The learner's id.</param>
        /// <param name="isLearnerArchived">True if the caller already knows the learner is archived.</param>
        Learner GetLearner(int learnerId, bool isLearnerArchived);
    }
}
