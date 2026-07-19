using System;
using HyperCasualModules.Core.SaveSystem;
using NUnit.Framework;

namespace HyperCasualModules.Tests.Core
{
    public sealed class PlayerPrefsSaveStoreTests
    {
        [Serializable]
        private sealed class SampleData
        {
            public int Level;
            public string PlayerName;
        }

        private string _key;
        private PlayerPrefsSaveStore _store;

        [SetUp]
        public void SetUp()
        {
            _key = $"test-{Guid.NewGuid():N}";
            _store = new PlayerPrefsSaveStore("hcm-tests");
        }

        [TearDown]
        public void TearDown()
        {
            _store.Delete(_key);
        }

        [Test]
        public void SaveThenLoad_RestoresSerializedData()
        {
            _store.Save(_key, new SampleData { Level = 7, PlayerName = "Nova" });

            var loaded = _store.TryLoad(_key, out SampleData data);

            Assert.That(loaded, Is.True);
            Assert.That(data.Level, Is.EqualTo(7));
            Assert.That(data.PlayerName, Is.EqualTo("Nova"));
        }

        [Test]
        public void Delete_RemovesSavedData()
        {
            _store.Save(_key, new SampleData { Level = 1 });

            var deleted = _store.Delete(_key);

            Assert.That(deleted, Is.True);
            Assert.That(_store.TryLoad(_key, out SampleData _), Is.False);
        }
    }
}
