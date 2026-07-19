using System;
using HyperCasualModules.Core.ServerTime;
using HyperCasualModules.Meta.Attendance;
using HyperCasualModules.Meta.Currency;
using HyperCasualModules.Meta.Rewards;
using NUnit.Framework;

namespace HyperCasualModules.Tests.Meta
{
    public sealed class AttendanceServiceTests
    {
        private sealed class FakeClock : IClock
        {
            public DateTime UtcNow { get; set; }
        }

        [Test]
        public void TryClaim_SameUtcDay_CannotClaimTwice()
        {
            var service = CreateService(new DateTime(2026, 7, 17, 1, 0, 0, DateTimeKind.Utc), out _, out _);

            var first = service.TryClaim(out var firstDay);
            var second = service.TryClaim(out _);

            Assert.That(first, Is.True);
            Assert.That(firstDay, Is.EqualTo(1));
            Assert.That(second, Is.False);
        }

        [Test]
        public void TryClaim_ConsecutiveDay_AdvancesRewardDay()
        {
            var service = CreateService(new DateTime(2026, 7, 17, 23, 0, 0, DateTimeKind.Utc), out var clock, out var wallet);
            service.TryClaim(out _);
            clock.UtcNow = new DateTime(2026, 7, 18, 0, 1, 0, DateTimeKind.Utc);

            var claimed = service.TryClaim(out var rewardDay);

            Assert.That(claimed, Is.True);
            Assert.That(rewardDay, Is.EqualTo(2));
            Assert.That(wallet.GetBalance("coin"), Is.EqualTo(300));
        }

        [Test]
        public void TryClaim_AfterMissedDay_ResetsToFirstReward()
        {
            var service = CreateService(new DateTime(2026, 7, 17, 1, 0, 0, DateTimeKind.Utc), out var clock, out var wallet);
            service.TryClaim(out _);
            clock.UtcNow = new DateTime(2026, 7, 20, 1, 0, 0, DateTimeKind.Utc);

            service.TryClaim(out var rewardDay);

            Assert.That(rewardDay, Is.EqualTo(1));
            Assert.That(wallet.GetBalance("coin"), Is.EqualTo(200));
        }

        private static AttendanceService CreateService(DateTime now, out FakeClock clock, out CurrencyWallet wallet)
        {
            clock = new FakeClock { UtcNow = now };
            wallet = new CurrencyWallet();
            return new AttendanceService(
                clock,
                new RewardService(wallet),
                new[]
                {
                    new RewardBundle(new CurrencyReward("coin", 100)),
                    new RewardBundle(new CurrencyReward("coin", 200))
                });
        }
    }
}
