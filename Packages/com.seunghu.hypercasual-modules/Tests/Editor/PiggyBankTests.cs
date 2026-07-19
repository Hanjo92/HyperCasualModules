using HyperCasualModules.Meta.PiggyBank;
using NUnit.Framework;

namespace HyperCasualModules.Tests.Meta
{
    public sealed class PiggyBankTests
    {
        [Test]
        public void Deposit_ClampsAtCapacityAndReturnsAcceptedAmount()
        {
            var bank = new PiggyBank(100);

            var firstAccepted = bank.Deposit(70);
            var secondAccepted = bank.Deposit(50);

            Assert.That(firstAccepted, Is.EqualTo(70));
            Assert.That(secondAccepted, Is.EqualTo(30));
            Assert.That(bank.Balance, Is.EqualTo(100));
            Assert.That(bank.IsFull, Is.True);
        }

        [Test]
        public void Open_ReturnsBalanceAndEmptiesBank()
        {
            var bank = new PiggyBank(100);
            bank.Deposit(65);

            var released = bank.Open();

            Assert.That(released, Is.EqualTo(65));
            Assert.That(bank.Balance, Is.Zero);
            Assert.That(bank.FillRatio, Is.Zero);
        }
    }
}
