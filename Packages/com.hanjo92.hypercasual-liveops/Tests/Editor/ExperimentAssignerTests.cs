using HyperCasualModules.LiveOps.ABTesting;
using NUnit.Framework;

namespace HyperCasualModules.LiveOps.Tests
{
    public sealed class ExperimentAssignerTests
    {
        [Test]
        public void Assign_ReturnsSameVariantForSameUserAndExperiment()
        {
            var experiment = new ExperimentDefinition("shop-layout", new[]
            {
                new ExperimentVariant("control", 50),
                new ExperimentVariant("treatment", 50)
            });

            var first = new ExperimentAssigner().Assign("user-123", experiment);
            var second = new ExperimentAssigner().Assign("user-123", experiment);

            Assert.That(second.Id, Is.EqualTo(first.Id));
        }

        [Test]
        public void Assign_SkipsZeroWeightVariant()
        {
            var experiment = new ExperimentDefinition("forced", new[]
            {
                new ExperimentVariant("disabled", 0),
                new ExperimentVariant("enabled", 100)
            });

            var assigned = new ExperimentAssigner().Assign("any-user", experiment);

            Assert.That(assigned.Id, Is.EqualTo("enabled"));
        }
    }
}
