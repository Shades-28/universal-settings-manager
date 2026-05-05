using System.Collections.Generic;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Default <see cref="ISettingsSaver"/> that persists the entire settings dictionary
    /// as a single JSON blob in <see cref="PlayerPrefs"/> under the configured key.
    /// </summary>
    public class PlayerPrefsSettingsSaver : ISettingsSaver
    {
        /// <inheritdoc/>
        public void Save(string key, int schemaVersion, IReadOnlyDictionary<string, SettingValue> values)
        {
            if (string.IsNullOrEmpty(key)) return;
            var json = SettingsJson.Serialize(schemaVersion, values);
            PlayerPrefs.SetString(key, json);
            PlayerPrefs.Save();
        }

        /// <inheritdoc/>
        public bool TryLoad(string key, out int schemaVersion, out Dictionary<string, SettingValue> values)
        {
            schemaVersion = 0;
            values = new Dictionary<string, SettingValue>();
            if (string.IsNullOrEmpty(key) || !PlayerPrefs.HasKey(key)) return false;
            var json = PlayerPrefs.GetString(key, string.Empty);
            return SettingsJson.TryDeserialize(json, out schemaVersion, out values);
        }

        /// <inheritdoc/>
        public void Delete(string key)
        {
            if (string.IsNullOrEmpty(key)) return;
            if (PlayerPrefs.HasKey(key)) PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }
    }
}
