using System.Collections.Generic;
using Ncfe.CodeTest.Abstractions;

namespace Ncfe.CodeTest
{
    // Now implements IFailoverRepository so it can be substituted in tests. Its method signature is unchanged.
    public class FailoverRepository : IFailoverRepository
    {
        public List<FailoverEntry> GetFailOverEntries()
        {
            // return all from fail entries from database
            return new List<FailoverEntry>();
        }
    }
}
