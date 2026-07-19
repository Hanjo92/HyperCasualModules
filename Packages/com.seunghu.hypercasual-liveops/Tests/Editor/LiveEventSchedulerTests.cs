using System;
using HyperCasualModules.Core.ServerTime;
using HyperCasualModules.LiveOps.Events;
using NUnit.Framework;

namespace HyperCasualModules.LiveOps.Tests
{
    public sealed class LiveEventSchedulerTests
    {
        private sealed class FakeClock : IClock
        {
            public DateTime UtcNow { get; set; }
        }

        [Test]
        public void GetStatus_ReturnsUpcomingActiveAndEndedFromUtcWindow()
        {
            var clock = new FakeClock();
            var definition = new LiveEventDefinition(
                "summer",
                Utc(10),
                Utc(20));
            var scheduler = new LiveEventScheduler(clock, new[] { definition });

            clock.UtcNow = Utc(9);
            Assert.That(scheduler.GetStatus("summer"), Is.EqualTo(LiveEventStatus.Upcoming));

            clock.UtcNow = Utc(10);
            Assert.That(scheduler.GetStatus("summer"), Is.EqualTo(LiveEventStatus.Active));

            clock.UtcNow = Utc(20);
            Assert.That(scheduler.GetStatus("summer"), Is.EqualTo(LiveEventStatus.Ended));
        }

        [Test]
        public void GetActiveEvents_ReturnsOnlyEventsInsideCurrentWindow()
        {
            var clock = new FakeClock { UtcNow = Utc(15) };
            var scheduler = new LiveEventScheduler(clock, new[]
            {
                new LiveEventDefinition("active", Utc(10), Utc(20)),
                new LiveEventDefinition("future", Utc(20), Utc(30))
            });

            var active = scheduler.GetActiveEvents();

            Assert.That(active, Has.Count.EqualTo(1));
            Assert.That(active[0].Id, Is.EqualTo("active"));
        }

        private static DateTime Utc(int day)
        {
            return new DateTime(2026, 7, day, 0, 0, 0, DateTimeKind.Utc);
        }
    }
}
