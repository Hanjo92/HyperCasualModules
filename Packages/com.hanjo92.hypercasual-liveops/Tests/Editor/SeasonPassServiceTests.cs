using HyperCasualModules.LiveOps.SeasonPass;
using HyperCasualModules.Meta.Currency;
using HyperCasualModules.Meta.Rewards;
using NUnit.Framework;

namespace HyperCasualModules.LiveOps.Tests
{
    public sealed class SeasonPassServiceTests
    {
        [Test]
        public void AddExperience_UnlocksTierAndFreeRewardCanBeClaimedOnce()
        {
            var service = CreateService(out var wallet);

            service.AddExperience(100);
            var firstClaim = service.TryClaimFree(2);
            var secondClaim = service.TryClaimFree(2);

            Assert.That(service.IsTierUnlocked(2), Is.True);
            Assert.That(firstClaim, Is.True);
            Assert.That(secondClaim, Is.False);
            Assert.That(wallet.GetBalance("coin"), Is.EqualTo(200));
        }

        [Test]
        public void TryClaimPremium_RequiresPremiumUnlock()
        {
            var service = CreateService(out var wallet);
            service.AddExperience(100);

            var beforeUnlock = service.TryClaimPremium(2);
            service.UnlockPremium();
            var afterUnlock = service.TryClaimPremium(2);

            Assert.That(beforeUnlock, Is.False);
            Assert.That(afterUnlock, Is.True);
            Assert.That(wallet.GetBalance("gem"), Is.EqualTo(5));
        }

        private static SeasonPassService CreateService(out CurrencyWallet wallet)
        {
            wallet = new CurrencyWallet();
            var rewards = new RewardService(wallet);
            var definition = new SeasonPassDefinition("season-1", new[]
            {
                new SeasonPassTier(1, 0,
                    new RewardBundle(new CurrencyReward("coin", 100)),
                    new RewardBundle(new CurrencyReward("gem", 1))),
                new SeasonPassTier(2, 100,
                    new RewardBundle(new CurrencyReward("coin", 200)),
                    new RewardBundle(new CurrencyReward("gem", 5)))
            });
            return new SeasonPassService(definition, rewards);
        }
    }
}
