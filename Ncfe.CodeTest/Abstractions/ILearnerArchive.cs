namespace Ncfe.CodeTest.Abstractions
{
    /// <summary>
    /// Abstraction over the archive data store.
    /// Exists so LearnerService depends on an interface (Dependency Inversion) rather than
    /// the concrete <see cref="ArchivedDataService"/>, whose signature we are not allowed to change.
    /// </summary>
    public interface ILearnerArchive
    {
        Learner GetArchivedLearner(int learnerId);
    }
}
