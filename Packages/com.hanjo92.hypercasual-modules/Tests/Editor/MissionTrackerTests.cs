using HyperCasualModules.Meta.Currency;
using HyperCasualModules.Meta.Missions;
using HyperCasualModules.Meta.Rewards;
using NUnit.Framework;

namespace HyperCasualModules.Tests.Meta
{
    public sealed class MissionTrackerTests
    {
        [Test]
        public void Record_AdvancesMatchingMissionAndClampsAtTarget()
        {
            var tracker = CreateTracker(out _);
            tracker.Register(new MissionDefinition("daily-clear-3", "stage_clear", 3,
                new RewardBundle(new CurrencyReward("coin", 100))));

            tracker.Record("stage_clear", 5);

            var progress = tracker.GetProgress("daily-clear-3");
            Assert.That(progress.Current, Is.EqualTo(3));
            Assert.That(progress.IsComplete, Is.True);
        }

        [Test]
        public void TryClaim_GrantsRewardOnlyOnceAfterCompletion()
        {
            var tracker = CreateTracker(out var wallet);
            tracker.Register(new MissionDefinition("daily-play", "game_play", 1,
                new RewardBundle(new CurrencyReward("coin", 50))));
            tracker.Record("game_play");

            var firstClaim = tracker.TryClaim("daily-play");
            var secondClaim = tracker.TryClaim("daily-play");

            Assert.That(firstClaim, Is.True);
            Assert.That(secondClaim, Is.False);
            Assert.That(wallet.GetBalance("coin"), Is.EqualTo(50));
            Assert.That(tracker.GetProgress("daily-play").IsClaimed, Is.True);
        }

        private static MissionTracker CreateTracker(out CurrencyWallet wallet)
        {
            wallet = new CurrencyWallet();
            return new MissionTracker(new RewardService(wallet));
        }
    }
}
