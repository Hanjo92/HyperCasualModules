using HyperCasualModules.LiveOps.EventShop;
using HyperCasualModules.Meta.Currency;
using HyperCasualModules.Meta.Rewards;
using NUnit.Framework;

namespace HyperCasualModules.LiveOps.Tests
{
    public sealed class EventShopServiceTests
    {
        [Test]
        public void TryPurchase_SpendsEventCurrencyAndGrantsReward()
        {
            var service = CreateService(out var wallet);
            wallet.Add("event-token", 10);

            var purchased = service.TryPurchase("coin-pack");

            Assert.That(purchased, Is.True);
            Assert.That(wallet.GetBalance("event-token"), Is.EqualTo(5));
            Assert.That(wallet.GetBalance("coin"), Is.EqualTo(500));
        }

        [Test]
        public void TryPurchase_AfterPurchaseLimit_ReturnsFalseWithoutSpending()
        {
            var service = CreateService(out var wallet);
            wallet.Add("event-token", 20);
            service.TryPurchase("coin-pack");

            var secondPurchase = service.TryPurchase("coin-pack");

            Assert.That(secondPurchase, Is.False);
            Assert.That(wallet.GetBalance("event-token"), Is.EqualTo(15));
            Assert.That(service.GetPurchaseCount("coin-pack"), Is.EqualTo(1));
        }

        [Test]
        public void TryPurchase_WithoutEnoughCurrency_ReturnsFalse()
        {
            var service = CreateService(out var wallet);

            Assert.That(service.TryPurchase("coin-pack"), Is.False);
            Assert.That(wallet.GetBalance("coin"), Is.Zero);
        }

        private static EventShopService CreateService(out CurrencyWallet wallet)
        {
            wallet = new CurrencyWallet();
            var rewardService = new RewardService(wallet);
            return new EventShopService(wallet, rewardService, new[]
            {
                new EventShopItem(
                    "coin-pack",
                    "event-token",
                    5,
                    new RewardBundle(new CurrencyReward("coin", 500)),
                    purchaseLimit: 1)
            });
        }
    }
}
