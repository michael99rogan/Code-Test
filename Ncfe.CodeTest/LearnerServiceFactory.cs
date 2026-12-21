using System.Configuration;
using Ncfe.CodeTest.Adapters;
using Ncfe.CodeTest.Abstractions;
using Ncfe.CodeTest.Failover;

namespace Ncfe.CodeTest
{
    /// <summary>
    /// Composition root ("poor man's DI"): the ONE place that knows about concrete types and wires
    /// the object graph together. Existing callers that used to write "new LearnerService()" can
    /// call LearnerServiceFactory.Create() instead.
    /// If the host application later adopts a DI container, replace this class with registrations.
    /// </summary>
    public static class LearnerServiceFactory
    {
        public static ILearnerService Create()
        {
            var settings = new AppConfigFailoverSettings(ConfigurationManager.AppSettings);

            var failoverPolicy = new FailoverModePolicy(
                new FailoverRepository(),
                settings,
                new SystemClock());

            var dataSource = new FailoverAwareLearnerDataSource(
                new PrimaryLearnerDataSource(new LearnerDataAccess()),
                new FailoverLearnerDataSource(),
                failoverPolicy);

            var archive = new ArchivedLearnerAdapter(new ArchivedDataService());

            return new LearnerService(archive, dataSource);
        }
    }
}
