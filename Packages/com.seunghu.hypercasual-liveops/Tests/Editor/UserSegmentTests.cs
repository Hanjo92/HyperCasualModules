using HyperCasualModules.LiveOps.UserSegments;
using NUnit.Framework;

namespace HyperCasualModules.LiveOps.Tests
{
    public sealed class UserSegmentTests
    {
        [Test]
        public void Matches_ReturnsTrueWhenAllConfiguredConditionsMatch()
        {
            var segment = new UserSegmentDefinition(
                "kr-payers",
                minLevel: 10,
                maxLevel: 50,
                requiredPayerState: true,
                countryCodes: new[] { "KR", "JP" });
            var profile = new UserProfile("user-1", 20, true, "kr", 14);

            Assert.That(segment.Matches(profile), Is.True);
        }

        [TestCase(9, true, "KR")]
        [TestCase(20, false, "KR")]
        [TestCase(20, true, "US")]
        public void Matches_ReturnsFalseWhenAnyConfiguredConditionFails(int level, bool isPayer, string country)
        {
            var segment = new UserSegmentDefinition(
                "kr-payers",
                minLevel: 10,
                maxLevel: 50,
                requiredPayerState: true,
                countryCodes: new[] { "KR", "JP" });

            var matches = segment.Matches(new UserProfile("user-1", level, isPayer, country, 14));

            Assert.That(matches, Is.False);
        }
    }
}
