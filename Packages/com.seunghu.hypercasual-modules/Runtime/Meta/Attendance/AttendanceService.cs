using System;
using System.Collections.Generic;
using HyperCasualModules.Core.ServerTime;
using HyperCasualModules.Meta.Rewards;

namespace HyperCasualModules.Meta.Attendance
{
    [Serializable]
    public sealed class AttendanceState
    {
        public long LastClaimUtcTicks;
        public int Streak;

        public bool HasClaimed => LastClaimUtcTicks > 0;
        public DateTime LastClaimUtc => HasClaimed
            ? new DateTime(LastClaimUtcTicks, DateTimeKind.Utc)
            : default;
    }

    public sealed class AttendanceService
    {
        private readonly IClock _clock;
        private readonly RewardService _rewardService;
        private readonly RewardBundle[] _rewards;
        private readonly AttendanceState _state;

        public AttendanceService(
            IClock clock,
            RewardService rewardService,
            IReadOnlyList<RewardBundle> rewards,
            AttendanceState state = null)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _rewardService = rewardService ?? throw new ArgumentNullException(nameof(rewardService));
            if (rewards == null || rewards.Count == 0)
            {
                throw new ArgumentException("At least one attendance reward is required.", nameof(rewards));
            }

            _rewards = new RewardBundle[rewards.Count];
            for (var index = 0; index < rewards.Count; index++)
            {
                _rewards[index] = rewards[index] ?? throw new ArgumentException("Rewards cannot contain null.", nameof(rewards));
            }

            _state = state ?? new AttendanceState();
        }

        public AttendanceState State => _state;
        public int CurrentStreak => _state.Streak;

        public bool CanClaim
        {
            get
            {
                if (!_state.HasClaimed)
                {
                    return true;
                }

                return _clock.UtcNow.Date > _state.LastClaimUtc.Date;
            }
        }

        public bool TryClaim(out int rewardDay)
        {
            rewardDay = 0;
            if (!CanClaim)
            {
                return false;
            }

            var today = _clock.UtcNow.Date;
            var isConsecutive = _state.HasClaimed && _state.LastClaimUtc.Date.AddDays(1) == today;
            _state.Streak = isConsecutive ? checked(_state.Streak + 1) : 1;

            var rewardIndex = (_state.Streak - 1) % _rewards.Length;
            _rewardService.Grant(_rewards[rewardIndex]);
            _state.LastClaimUtcTicks = today.Ticks;
            rewardDay = rewardIndex + 1;
            return true;
        }
    }
}
