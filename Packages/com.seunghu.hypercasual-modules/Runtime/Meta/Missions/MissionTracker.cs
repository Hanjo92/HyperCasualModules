using System;
using System.Collections.Generic;
using HyperCasualModules.Meta.Rewards;

namespace HyperCasualModules.Meta.Missions
{
    public sealed class MissionDefinition
    {
        public MissionDefinition(string id, string eventId, long target, RewardBundle reward)
        {
            Id = ValidateText(id, nameof(id));
            EventId = ValidateText(eventId, nameof(eventId));
            if (target <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(target), "Target must be positive.");
            }

            Target = target;
            Reward = reward ?? throw new ArgumentNullException(nameof(reward));
        }

        public string Id { get; }
        public string EventId { get; }
        public long Target { get; }
        public RewardBundle Reward { get; }

        private static string ValidateText(string value, string parameter)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Value cannot be empty.", parameter);
            }

            return value.Trim();
        }
    }

    public readonly struct MissionProgress
    {
        public MissionProgress(long current, long target, bool isClaimed)
        {
            Current = current;
            Target = target;
            IsClaimed = isClaimed;
        }

        public long Current { get; }
        public long Target { get; }
        public bool IsComplete => Current >= Target;
        public bool IsClaimed { get; }
    }

    public sealed class MissionTracker
    {
        private sealed class State
        {
            public MissionDefinition Definition;
            public long Current;
            public bool IsClaimed;
        }

        private readonly Dictionary<string, State> _missions = new Dictionary<string, State>();
        private readonly RewardService _rewardService;

        public MissionTracker(RewardService rewardService)
        {
            _rewardService = rewardService ?? throw new ArgumentNullException(nameof(rewardService));
        }

        public void Register(MissionDefinition definition)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (_missions.ContainsKey(definition.Id))
            {
                throw new InvalidOperationException($"Mission '{definition.Id}' is already registered.");
            }

            _missions.Add(definition.Id, new State { Definition = definition });
        }

        public void Record(string eventId, long amount = 1)
        {
            if (string.IsNullOrWhiteSpace(eventId))
            {
                throw new ArgumentException("Event ID cannot be empty.", nameof(eventId));
            }

            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
            }

            var normalizedEventId = eventId.Trim();
            foreach (var state in _missions.Values)
            {
                if (state.IsClaimed || state.Definition.EventId != normalizedEventId)
                {
                    continue;
                }

                state.Current = Math.Min(state.Definition.Target, checked(state.Current + amount));
            }
        }

        public MissionProgress GetProgress(string missionId)
        {
            var state = GetState(missionId);
            return new MissionProgress(state.Current, state.Definition.Target, state.IsClaimed);
        }

        public bool TryClaim(string missionId)
        {
            var state = GetState(missionId);
            if (state.IsClaimed || state.Current < state.Definition.Target)
            {
                return false;
            }

            _rewardService.Grant(state.Definition.Reward);
            state.IsClaimed = true;
            return true;
        }

        private State GetState(string missionId)
        {
            if (string.IsNullOrWhiteSpace(missionId) || !_missions.TryGetValue(missionId.Trim(), out var state))
            {
                throw new KeyNotFoundException($"Mission '{missionId}' is not registered.");
            }

            return state;
        }
    }
}
