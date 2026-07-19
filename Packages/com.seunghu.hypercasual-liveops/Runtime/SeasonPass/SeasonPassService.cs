using System;
using System.Collections.Generic;
using HyperCasualModules.Meta.Rewards;

namespace HyperCasualModules.LiveOps.SeasonPass
{
    public sealed class SeasonPassTier
    {
        public SeasonPassTier(int level, long requiredExperience, RewardBundle freeReward, RewardBundle premiumReward = null)
        {
            if (level <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(level));
            }

            if (requiredExperience < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(requiredExperience));
            }

            Level = level;
            RequiredExperience = requiredExperience;
            FreeReward = freeReward ?? throw new ArgumentNullException(nameof(freeReward));
            PremiumReward = premiumReward;
        }

        public int Level { get; }
        public long RequiredExperience { get; }
        public RewardBundle FreeReward { get; }
        public RewardBundle PremiumReward { get; }
    }

    public sealed class SeasonPassDefinition
    {
        private readonly Dictionary<int, SeasonPassTier> _tiers = new Dictionary<int, SeasonPassTier>();

        public SeasonPassDefinition(string id, IReadOnlyList<SeasonPassTier> tiers)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Season ID cannot be empty.", nameof(id));
            }

            if (tiers == null || tiers.Count == 0)
            {
                throw new ArgumentException("At least one tier is required.", nameof(tiers));
            }

            Id = id.Trim();
            long previousRequirement = -1;
            foreach (var tier in tiers)
            {
                if (tier == null)
                {
                    throw new ArgumentException("Tiers cannot contain null.", nameof(tiers));
                }

                if (_tiers.ContainsKey(tier.Level))
                {
                    throw new InvalidOperationException($"Tier level {tier.Level} is duplicated.");
                }

                if (tier.RequiredExperience < previousRequirement)
                {
                    throw new ArgumentException("Tier experience requirements must be ascending.", nameof(tiers));
                }

                _tiers.Add(tier.Level, tier);
                previousRequirement = tier.RequiredExperience;
            }
        }

        public string Id { get; }

        public SeasonPassTier GetTier(int level)
        {
            if (!_tiers.TryGetValue(level, out var tier))
            {
                throw new KeyNotFoundException($"Season tier {level} is not defined.");
            }

            return tier;
        }
    }

    [Serializable]
    public sealed class SeasonPassState
    {
        public long Experience;
        public bool PremiumUnlocked;
        public List<int> ClaimedFreeLevels = new List<int>();
        public List<int> ClaimedPremiumLevels = new List<int>();
    }

    public sealed class SeasonPassService
    {
        private readonly SeasonPassDefinition _definition;
        private readonly RewardService _rewardService;
        private readonly SeasonPassState _state;
        private readonly HashSet<int> _claimedFree;
        private readonly HashSet<int> _claimedPremium;

        public SeasonPassService(
            SeasonPassDefinition definition,
            RewardService rewardService,
            SeasonPassState state = null)
        {
            _definition = definition ?? throw new ArgumentNullException(nameof(definition));
            _rewardService = rewardService ?? throw new ArgumentNullException(nameof(rewardService));
            _state = state ?? new SeasonPassState();
            _state.ClaimedFreeLevels ??= new List<int>();
            _state.ClaimedPremiumLevels ??= new List<int>();
            _claimedFree = new HashSet<int>(_state.ClaimedFreeLevels);
            _claimedPremium = new HashSet<int>(_state.ClaimedPremiumLevels);
        }

        public SeasonPassState State => _state;
        public long Experience => _state.Experience;
        public bool IsPremiumUnlocked => _state.PremiumUnlocked;

        public void AddExperience(long amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Experience must be positive.");
            }

            _state.Experience = checked(_state.Experience + amount);
        }

        public bool IsTierUnlocked(int level)
        {
            return Experience >= _definition.GetTier(level).RequiredExperience;
        }

        public bool UnlockPremium()
        {
            if (_state.PremiumUnlocked)
            {
                return false;
            }

            _state.PremiumUnlocked = true;
            return true;
        }

        public bool TryClaimFree(int level)
        {
            var tier = _definition.GetTier(level);
            if (!IsTierUnlocked(level) || _claimedFree.Contains(level))
            {
                return false;
            }

            _rewardService.Grant(tier.FreeReward);
            _claimedFree.Add(level);
            _state.ClaimedFreeLevels.Add(level);
            return true;
        }

        public bool TryClaimPremium(int level)
        {
            var tier = _definition.GetTier(level);
            if (!_state.PremiumUnlocked || tier.PremiumReward == null ||
                !IsTierUnlocked(level) || _claimedPremium.Contains(level))
            {
                return false;
            }

            _rewardService.Grant(tier.PremiumReward);
            _claimedPremium.Add(level);
            _state.ClaimedPremiumLevels.Add(level);
            return true;
        }
    }
}
