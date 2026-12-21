using System;

namespace Ncfe.CodeTest.Abstractions
{
    /// <summary>
    /// Abstraction over the system clock so time-dependent logic can be tested deterministically.
    /// </summary>
    public interface IClock
    {
        DateTime Now { get; }
    }
}
