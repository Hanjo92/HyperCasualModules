using HyperCasualModules.Meta.Currency;
using HyperCasualModules.Meta.Rewards;
using NUnit.Framework;

namespace HyperCasualModules.Tests.Meta
{
    public sealed class RewardServiceTests
    {
        [Test]
        public void Grant_AddsEveryCurrencyRewardToWallet()
        {
            var wallet = new CurrencyWallet();
            var service = new RewardService(wallet);
            var bundle = new RewardBundle(
                new CurrencyReward("coin", 500),
                new CurrencyReward("gem", 5));

            service.Grant(bundle);

            Assert.That(wallet.GetBalance("coin"), Is.EqualTo(500));
            Assert.That(wallet.GetBalance("gem"), Is.EqualTo(5));
        }
    }
}
