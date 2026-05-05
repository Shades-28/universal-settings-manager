using System.Collections.Generic;

namespace Rinval.USM
{
    /// <summary>
    /// Pluggable persistence backend for the settings system.
    /// The default implementation is <see cref="PlayerPrefsSettingsSaver"/>.
    /// Custom implementations can persist to disk, cloud, or any other store.
    /// </summary>
    public interface ISettingsSaver
    {
        /// <summary>
        /// Save the entire setting set under the given key.
        /// Implementations should be atomic where possible (write-temp-then-rename for files).
        /// </summary>
        /// <param name="key">The persistence key from <see cref="SettingsConfig.SaveKey"/>.</param>
        /// <param name="schemaVersion">Schema version to store alongside data.</param>
        /// <param name="values">The setting values to persist, keyed by setting id.</param>
        void Save(string key, int schemaVersion, IReadOnlyDictionary<string, SettingValue> values);

        /// <summary>
        /// Load values previously persisted under the given key.
        /// Returns false if no saved data exists or the data is invalid; in that case
        /// <paramref name="values"/> is set to an empty dictionary and the runtime
        /// falls back to defaults from the config.
        /// </summary>
        bool TryLoad(string key, out int schemaVersion, out Dictionary<string, SettingValue> values);

        /// <summary>
        /// Delete persisted data under the given key. Used by the global reset path.
        /// </summary>
        void Delete(string key);
    }
}
