using System;
using UnityEngine;

namespace HyperCasualModules.Core.SaveSystem
{
    public interface ISaveStore
    {
        void Save<T>(string key, T value);
        bool TryLoad<T>(string key, out T value);
        bool Delete(string key);
        bool HasKey(string key);
    }

    public sealed class PlayerPrefsSaveStore : ISaveStore
    {
        private readonly string _prefix;

        public PlayerPrefsSaveStore(string prefix = "hyper-casual-modules")
        {
            if (string.IsNullOrWhiteSpace(prefix))
            {
                throw new ArgumentException("Prefix cannot be empty.", nameof(prefix));
            }

            _prefix = prefix.Trim();
        }

        public void Save<T>(string key, T value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            PlayerPrefs.SetString(BuildKey(key), JsonUtility.ToJson(value));
            PlayerPrefs.Save();
        }

        public bool TryLoad<T>(string key, out T value)
        {
            var fullKey = BuildKey(key);
            if (!PlayerPrefs.HasKey(fullKey))
            {
                value = default;
                return false;
            }

            value = JsonUtility.FromJson<T>(PlayerPrefs.GetString(fullKey));
            return value != null;
        }

        public bool Delete(string key)
        {
            var fullKey = BuildKey(key);
            if (!PlayerPrefs.HasKey(fullKey))
            {
                return false;
            }

            PlayerPrefs.DeleteKey(fullKey);
            PlayerPrefs.Save();
            return true;
        }

        public bool HasKey(string key)
        {
            return PlayerPrefs.HasKey(BuildKey(key));
        }

        private string BuildKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException("Key cannot be empty.", nameof(key));
            }

            return $"{_prefix}:{key.Trim()}";
        }
    }
}
