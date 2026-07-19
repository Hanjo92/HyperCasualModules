using System;

namespace HyperCasualModules.Core.ServerTime
{
    public interface IClock
    {
        DateTime UtcNow { get; }
    }

    public sealed class SystemClock : IClock
    {
        private SystemClock()
        {
        }

        public static SystemClock Instance { get; } = new SystemClock();

        public DateTime UtcNow => DateTime.UtcNow;
    }
}
