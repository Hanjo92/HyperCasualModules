using System;
using HyperCasualModules.Core.ServerTime;
using NUnit.Framework;

namespace HyperCasualModules.Tests.Core
{
    public sealed class SystemClockTests
    {
        [Test]
        public void UtcNow_ReturnsUtcTimeCloseToSystemTime()
        {
            var before = DateTime.UtcNow;

            var actual = SystemClock.Instance.UtcNow;

            var after = DateTime.UtcNow;
            Assert.That(actual.Kind, Is.EqualTo(DateTimeKind.Utc));
            Assert.That(actual, Is.InRange(before, after));
        }
    }
}
