using System.Collections.Generic;

namespace Ncfe.CodeTest.Abstractions
{
    /// <summary>
    /// Provides the recorded failed requests against the main learner data store.
    /// <see cref="FailoverRepository"/> implements this directly (its signature was not locked).
    /// </summary>
    public interface IFailoverRepository
    {
        List<FailoverEntry> GetFailOverEntries();
    }
}
