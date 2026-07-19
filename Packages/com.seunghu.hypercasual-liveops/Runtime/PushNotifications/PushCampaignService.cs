using System;
using System.Collections.Generic;
using HyperCasualModules.Core.ServerTime;
using HyperCasualModules.LiveOps.UserSegments;

namespace HyperCasualModules.LiveOps.PushNotifications
{
    public readonly struct PushNotificationRequest
    {
        public PushNotificationRequest(
            string campaignId,
            string userId,
            string title,
            string body,
            DateTime deliveryUtc)
        {
            CampaignId = campaignId;
            UserId = userId;
            Title = title;
            Body = body;
            DeliveryUtc = deliveryUtc;
        }

        public string CampaignId { get; }
        public string UserId { get; }
        public string Title { get; }
        public string Body { get; }
        public DateTime DeliveryUtc { get; }
    }

    public interface IPushNotificationGateway
    {
        bool Schedule(PushNotificationRequest request);
    }

    public sealed class PushCampaign
    {
        public PushCampaign(
            string id,
            string title,
            string body,
            DateTime deliveryUtc,
            UserSegmentDefinition segment = null)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Campaign ID cannot be empty.", nameof(id));
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title cannot be empty.", nameof(title));
            }

            if (string.IsNullOrWhiteSpace(body))
            {
                throw new ArgumentException("Body cannot be empty.", nameof(body));
            }

            if (deliveryUtc.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException("Delivery time must use UTC.", nameof(deliveryUtc));
            }

            Id = id.Trim();
            Title = title;
            Body = body;
            DeliveryUtc = deliveryUtc;
            Segment = segment;
        }

        public string Id { get; }
        public string Title { get; }
        public string Body { get; }
        public DateTime DeliveryUtc { get; }
        public UserSegmentDefinition Segment { get; }
    }

    [Serializable]
    public sealed class PushCampaignState
    {
        public List<string> ScheduledCampaignIds = new List<string>();
    }

    public sealed class PushCampaignService
    {
        private readonly IClock _clock;
        private readonly IPushNotificationGateway _gateway;
        private readonly PushCampaignState _state;
        private readonly HashSet<string> _scheduledCampaignIds;

        public PushCampaignService(
            IClock clock,
            IPushNotificationGateway gateway,
            PushCampaignState state = null)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _gateway = gateway ?? throw new ArgumentNullException(nameof(gateway));
            _state = state ?? new PushCampaignState();
            _state.ScheduledCampaignIds ??= new List<string>();
            _scheduledCampaignIds = new HashSet<string>(_state.ScheduledCampaignIds, StringComparer.Ordinal);
        }

        public PushCampaignState State => _state;

        public bool TrySchedule(PushCampaign campaign, UserProfile profile)
        {
            if (campaign == null)
            {
                throw new ArgumentNullException(nameof(campaign));
            }

            if (profile == null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            if (_scheduledCampaignIds.Contains(campaign.Id) || campaign.DeliveryUtc <= _clock.UtcNow)
            {
                return false;
            }

            if (campaign.Segment != null && !campaign.Segment.Matches(profile))
            {
                return false;
            }

            var request = new PushNotificationRequest(
                campaign.Id,
                profile.UserId,
                campaign.Title,
                campaign.Body,
                campaign.DeliveryUtc);
            if (!_gateway.Schedule(request))
            {
                return false;
            }

            _scheduledCampaignIds.Add(campaign.Id);
            _state.ScheduledCampaignIds.Add(campaign.Id);
            return true;
        }
    }
}
