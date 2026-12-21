using NUnit.Framework;
using Ncfe.CodeTest.Abstractions;

namespace Ncfe.CodeTest.Tests
{
    [TestFixture]
    public class LearnerServiceFactoryTests
    {
        // Smoke test: proves the object graph is wired up correctly with the real (stub) classes.
        [Test]
        public void Create_ReturnsWorkingService_ForArchivedLearner()
        {
            ILearnerService service = LearnerServiceFactory.Create();

            Assert.IsNotNull(service.GetLearner(1, isLearnerArchived: true));
        }

        [Test]
        public void Create_ReturnsWorkingService_ForNonArchivedLearner()
        {
            ILearnerService service = LearnerServiceFactory.Create();

            // The stub data stores return an empty response, so we only assert that the wiring doesn't throw.
            Assert.DoesNotThrow(() => service.GetLearner(1, isLearnerArchived: false));
        }
    }
}
