using System;

namespace Ncfe.CodeTest.Abstractions
{
    /// <summary>
    /// Configuration that drives failover behaviour. Keeping this behind an interface means the
    /// business logic never touches ConfigurationManager (a static, untestable dependency).
    /// </summary>
    public interface IFailoverSettings
    {
        /// <summary>Master switch. When false, failover mode is never entered.</summary>
        bool IsFailoverModeEnabled { get; }

        /// <summary>Failover is triggered when failed requests in the window EXCEED this number.</summary>
        int FailedRequestThreshold { get; }

        /// <summary>How far back to look when counting failed requests.</summary>
        TimeSpan FailureWindow { get; }
    }
}
