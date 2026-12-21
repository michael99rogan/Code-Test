using System;
using System.Collections.Generic;
using Ncfe.CodeTest.Abstractions;

namespace Ncfe.CodeTest.Tests
{
    // Hand-written test doubles. They are tiny, need no mocking framework, and record how they were
    // called so tests can assert on interactions as well as results.

    /// <summary>Clock frozen at a fixed instant.</summary>
    internal class FakeClock : IClock
    {
        public FakeClock(DateTime now) { Now = now; }
        public DateTime Now { get; set; }
    }

    internal class FakeFailoverSettings : IFailoverSettings
    {
        public bool IsFailoverModeEnabled { get; set; }
        public int FailedRequestThreshold { get; set; } = 100;
        public TimeSpan FailureWindow { get; set; } = TimeSpan.FromMinutes(10);
    }

    internal class FakeFailoverRepository : IFailoverRepository
    {
        public List<FailoverEntry> Entries { get; set; } = new List<FailoverEntry>();
        public int CallCount { get; private set; }

        public List<FailoverEntry> GetFailOverEntries()
        {
            CallCount++;
            return Entries;
        }
    }

    internal class FakeFailoverModePolicy : IFailoverModePolicy
    {
        public bool Active { get; set; }
        public bool IsFailoverModeActive() { return Active; }
    }

    internal class FakeLearnerArchive : ILearnerArchive
    {
        public Learner LearnerToReturn { get; set; } = new Learner { Id = 999, Name = "Archived" };
        public List<int> RequestedIds { get; } = new List<int>();

        public Learner GetArchivedLearner(int learnerId)
        {
            RequestedIds.Add(learnerId);
            return LearnerToReturn;
        }
    }

    internal class FakeLearnerDataSource : ILearnerDataSource
    {
        public LearnerResponse ResponseToReturn { get; set; } = new LearnerResponse();
        public List<int> RequestedIds { get; } = new List<int>();

        public LearnerResponse GetLearnerResponse(int learnerId)
        {
            RequestedIds.Add(learnerId);
            return ResponseToReturn;
        }
    }
}
