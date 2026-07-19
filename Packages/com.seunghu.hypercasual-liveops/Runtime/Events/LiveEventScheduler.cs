using System;
using System.Collections.Generic;
using HyperCasualModules.Core.ServerTime;

namespace HyperCasualModules.LiveOps.Events
{
    public enum LiveEventStatus
    {
        Upcoming,
        Active,
        Ended
    }

    public sealed class LiveEventDefinition
    {
        public LiveEventDefinition(string id, DateTime startUtc, DateTime endUtc)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Event ID cannot be empty.", nameof(id));
            }

            if (startUtc.Kind != DateTimeKind.Utc || endUtc.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException("Event dates must use UTC.");
            }

            if (endUtc <= startUtc)
            {
                throw new ArgumentException("Event end must be later than start.", nameof(endUtc));
            }

            Id = id.Trim();
            StartUtc = startUtc;
            EndUtc = endUtc;
        }

        public string Id { get; }
        public DateTime StartUtc { get; }
        public DateTime EndUtc { get; }
    }

    public sealed class LiveEventScheduler
    {
        private readonly IClock _clock;
        private readonly Dictionary<string, LiveEventDefinition> _events =
            new Dictionary<string, LiveEventDefinition>();

        public LiveEventScheduler(IClock clock, IReadOnlyList<LiveEventDefinition> definitions)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            if (definitions == null)
            {
                throw new ArgumentNullException(nameof(definitions));
            }

            foreach (var definition in definitions)
            {
                if (definition == null)
                {
                    throw new ArgumentException("Event definitions cannot contain null.", nameof(definitions));
                }

                if (_events.ContainsKey(definition.Id))
                {
                    throw new InvalidOperationException($"Event '{definition.Id}' is already registered.");
                }

                _events.Add(definition.Id, definition);
            }
        }

        public LiveEventStatus GetStatus(string eventId)
        {
            var definition = GetDefinition(eventId);
            var now = _clock.UtcNow;
            if (now < definition.StartUtc)
            {
                return LiveEventStatus.Upcoming;
            }

            return now < definition.EndUtc ? LiveEventStatus.Active : LiveEventStatus.Ended;
        }

        public IReadOnlyList<LiveEventDefinition> GetActiveEvents()
        {
            var active = new List<LiveEventDefinition>();
            foreach (var definition in _events.Values)
            {
                if (GetStatus(definition.Id) == LiveEventStatus.Active)
                {
                    active.Add(definition);
                }
            }

            active.Sort((left, right) => left.StartUtc.CompareTo(right.StartUtc));
            return active;
        }

        private LiveEventDefinition GetDefinition(string eventId)
        {
            if (string.IsNullOrWhiteSpace(eventId) || !_events.TryGetValue(eventId.Trim(), out var definition))
            {
                throw new KeyNotFoundException($"Event '{eventId}' is not registered.");
            }

            return definition;
        }
    }
}
