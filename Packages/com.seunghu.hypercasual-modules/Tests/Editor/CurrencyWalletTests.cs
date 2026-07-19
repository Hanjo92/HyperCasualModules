using HyperCasualModules.Meta.Currency;
using NUnit.Framework;

namespace HyperCasualModules.Tests.Meta
{
    public sealed class CurrencyWalletTests
    {
        [Test]
        public void Add_IncreasesSelectedCurrencyBalance()
        {
            var wallet = new CurrencyWallet();

            wallet.Add("coin", 125);

            Assert.That(wallet.GetBalance("coin"), Is.EqualTo(125));
            Assert.That(wallet.GetBalance("gem"), Is.Zero);
        }

        [Test]
        public void TrySpend_WithEnoughBalance_DecreasesBalance()
        {
            var wallet = new CurrencyWallet();
            wallet.Add("coin", 100);

            var spent = wallet.TrySpend("coin", 40);

            Assert.That(spent, Is.True);
            Assert.That(wallet.GetBalance("coin"), Is.EqualTo(60));
        }

        [Test]
        public void TrySpend_WithoutEnoughBalance_LeavesBalanceUnchanged()
        {
            var wallet = new CurrencyWallet();
            wallet.Add("coin", 20);

            var spent = wallet.TrySpend("coin", 30);

            Assert.That(spent, Is.False);
            Assert.That(wallet.GetBalance("coin"), Is.EqualTo(20));
        }
    }
}
