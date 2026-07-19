using System;
using System.Collections.Generic;
using HyperCasualModules.Core.ServerTime;
using HyperCasualModules.LiveOps.PushNotifications;
using HyperCasualModules.LiveOps.UserSegments;
using NUnit.Framework;

namespace HyperCasualModules.LiveOps.Tests
{
    public sealed class PushCampaignServiceTests
    {
        private sealed class FakeClock : IClock
        {
            public DateTime UtcNow { get; set; }
        }

        private sealed class FakeGateway : IPushNotificationGateway
        {
            public readonly List<PushNotificationRequest> Requests = new List<PushNotificationRequest>();

            public bool Schedule(PushNotificationRequest request)
            {
                Requests.Add(request);
                return true;
            }
        }

        [Test]
        public void TrySchedule_EligibleUser_SchedulesCampaignOnce()
        {
            var clock = new FakeClock { UtcNow = Utc(10) };
            var gateway = new FakeGateway();
            var service = new PushCampaignService(clock, gateway);
            var campaign = new PushCampaign(
                "event-start",
                "Event started",
                "Play now",
                Utc(11),
                new UserSegmentDefinition("level-10", minLevel: 10));
            var profile = new UserProfile("user-1", 20, false, "KR", 3);

            var first = service.TrySchedule(campaign, profile);
            var duplicate = service.TrySchedule(campaign, profile);

            Assert.That(first, Is.True);
            Assert.That(duplicate, Is.False);
            Assert.That(gateway.Requests, Has.Count.EqualTo(1));
            Assert.That(gateway.Requests[0].CampaignId, Is.EqualTo("event-start"));
        }

        [Test]
        public void TrySchedule_IneligibleUser_DoesNotCallGateway()
        {
            var clock = new FakeClock { UtcNow = Utc(10) };
            var gateway = new FakeGateway();
            var service = new PushCampaignService(clock, gateway);
            var campaign = new PushCampaign(
                "payer-offer",
                "Offer",
                "For payers",
                Utc(11),
                new UserSegmentDefinition("payers", requiredPayerState: true));

            var scheduled = service.TrySchedule(
                campaign,
                new UserProfile("user-1", 20, false, "KR", 3));

            Assert.That(scheduled, Is.False);
            Assert.That(gateway.Requests, Is.Empty);
        }

        private static DateTime Utc(int day)
        {
            return new DateTime(2026, 7, day, 0, 0, 0, DateTimeKind.Utc);
        }
    }
}
