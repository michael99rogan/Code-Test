namespace Ncfe.CodeTest.Abstractions
{
    /// <summary>
    /// A source of <see cref="LearnerResponse"/> records. Both the 3rd party web service and the
    /// failover database are exposed through this one contract, which makes them interchangeable
    /// (Liskov Substitution) and lets callers ignore which one is actually being used.
    /// </summary>
    public interface ILearnerDataSource
    {
        LearnerResponse GetLearnerResponse(int learnerId);
    }
}
