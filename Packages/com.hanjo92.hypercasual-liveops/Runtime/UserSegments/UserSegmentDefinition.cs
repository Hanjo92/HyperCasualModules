using System;
using System.Collections.Generic;

namespace HyperCasualModules.LiveOps.UserSegments
{
    public sealed class UserProfile
    {
        public UserProfile(string userId, int level, bool isPayer, string countryCode, int daysSinceInstall)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("User ID cannot be empty.", nameof(userId));
            }

            if (level < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(level));
            }

            if (daysSinceInstall < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(daysSinceInstall));
            }

            UserId = userId.Trim();
            Level = level;
            IsPayer = isPayer;
            CountryCode = string.IsNullOrWhiteSpace(countryCode)
                ? string.Empty
                : countryCode.Trim().ToUpperInvariant();
            DaysSinceInstall = daysSinceInstall;
        }

        public string UserId { get; }
        public int Level { get; }
        public bool IsPayer { get; }
        public string CountryCode { get; }
        public int DaysSinceInstall { get; }
    }

    public sealed class UserSegmentDefinition
    {
        private readonly HashSet<string> _countryCodes;

        public UserSegmentDefinition(
            string id,
            int minLevel = 0,
            int maxLevel = int.MaxValue,
            bool? requiredPayerState = null,
            IReadOnlyCollection<string> countryCodes = null,
            int minDaysSinceInstall = 0,
            int maxDaysSinceInstall = int.MaxValue)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Segment ID cannot be empty.", nameof(id));
            }

            if (minLevel < 0 || maxLevel < minLevel)
            {
                throw new ArgumentException("Invalid level range.");
            }

            if (minDaysSinceInstall < 0 || maxDaysSinceInstall < minDaysSinceInstall)
            {
                throw new ArgumentException("Invalid install-day range.");
            }

            Id = id.Trim();
            MinLevel = minLevel;
            MaxLevel = maxLevel;
            RequiredPayerState = requiredPayerState;
            MinDaysSinceInstall = minDaysSinceInstall;
            MaxDaysSinceInstall = maxDaysSinceInstall;
            _countryCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (countryCodes == null)
            {
                return;
            }

            foreach (var countryCode in countryCodes)
            {
                if (!string.IsNullOrWhiteSpace(countryCode))
                {
                    _countryCodes.Add(countryCode.Trim());
                }
            }
        }

        public string Id { get; }
        public int MinLevel { get; }
        public int MaxLevel { get; }
        public bool? RequiredPayerState { get; }
        public int MinDaysSinceInstall { get; }
        public int MaxDaysSinceInstall { get; }

        public bool Matches(UserProfile profile)
        {
            if (profile == null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            if (profile.Level < MinLevel || profile.Level > MaxLevel)
            {
                return false;
            }

            if (profile.DaysSinceInstall < MinDaysSinceInstall || profile.DaysSinceInstall > MaxDaysSinceInstall)
            {
                return false;
            }

            if (RequiredPayerState.HasValue && profile.IsPayer != RequiredPayerState.Value)
            {
                return false;
            }

            return _countryCodes.Count == 0 || _countryCodes.Contains(profile.CountryCode);
        }
    }
}
