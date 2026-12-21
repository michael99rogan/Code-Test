using System;
using Ncfe.CodeTest.Abstractions;

namespace Ncfe.CodeTest.Adapters
{
    /// <summary>Production clock. Uses local time to match the original implementation (DateTime.Now).</summary>
    public class SystemClock : IClock
    {
        public DateTime Now
        {
            get { return DateTime.Now; }
        }
    }
}
