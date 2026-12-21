using System;
using System.Linq;
using Ncfe.CodeTest.Abstractions;

namespace Ncfe.CodeTest.Failover
{
    /// <summary>
    /// Single responsibility: decide whether failover mode is active.
    /// Failover is active when it is enabled in configuration AND the number of failed requests
    /// inside the configured window exceeds the configured threshold.
    /// </summary>
    public class FailoverModePolicy : IFailoverModePolicy
    {
        private readonly IFailoverRepository _failoverRepository;
        private readonly IFailoverSettings _settings;
        private readonly IClock _clock;

        public FailoverModePolicy(IFailoverRepository failoverRepository, IFailoverSettings settings, IClock clock)
        {
            _failoverRepository = failoverRepository ?? throw new ArgumentNullException(nameof(failoverRepository));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public bool IsFailoverModeActive()
        {
            // Check the cheap config switch first. If failover is disabled there is no point
            // making a database call to count failures (the result could never change the outcome).
            if (!_settings.IsFailoverModeEnabled)
            {
                return false;
            }

            var entries = _failoverRepository.GetFailOverEntries();
            if (entries == null)
            {
                return false;
            }

            // Read the clock ONCE so every entry is judged against the same cut-off.
            // (The original re-evaluated DateTime.Now on every loop iteration.)
            var windowStart = _clock.Now - _settings.FailureWindow;

            // Strictly-after comparison preserves the original behaviour (entry > now - 10 minutes).
            var failedRequests = entries.Count(entry => entry.DateTime > windowStart);

            // Strictly-greater-than preserves the original behaviour (failedRequests > 100).
            return failedRequests > _settings.FailedRequestThreshold;
        }
    }
}
