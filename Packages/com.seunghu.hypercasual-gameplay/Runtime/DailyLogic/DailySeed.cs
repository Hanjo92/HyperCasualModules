using System;
using System.Text;

namespace HyperCasualModules.Gameplay.DailyLogic
{
    public static class DailySeed
    {
        public static int Create(DateTime utcDate, string puzzleId)
        {
            if (utcDate.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException("Daily puzzle date must use UTC.", nameof(utcDate));
            }

            if (string.IsNullOrWhiteSpace(puzzleId))
            {
                throw new ArgumentException("Puzzle ID cannot be empty.", nameof(puzzleId));
            }

            var value = $"{utcDate:yyyyMMdd}:{puzzleId.Trim()}";
            const uint offset = 2166136261;
            const uint prime = 16777619;
            var hash = offset;
            foreach (var item in Encoding.UTF8.GetBytes(value))
            {
                hash ^= item;
                hash *= prime;
            }

            return unchecked((int)hash);
        }
    }
}
