using System.Collections.Generic;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// The single configuration asset for the Universal Settings Manager.
    /// Holds the list of <see cref="SettingDefinition"/>s the runtime knows about,
    /// the persistence key, and global behavior flags.
    /// </summary>
    /// <remarks>
    /// On first launch the runtime loads the default config from
    /// <c>Resources/Rinval/USM/DefaultSettingsConfig</c>. Projects can override the
    /// active config by calling <see cref="Settings.UseConfig"/> before settings are first
    /// accessed, or by placing their own asset at the Resources path above.
    /// </remarks>
    [CreateAssetMenu(menuName = "Rinval/USM/Settings Config", fileName = "SettingsConfig", order = 0)]
    public class SettingsConfig : ScriptableObject
    {
        [Tooltip("Player-prefs key (or filename for JSON saver) under which settings persist.")]
        [SerializeField] private string saveKey = "Rinval.USM";

        [Tooltip("Schema version. Increment when removing or renaming settings to invalidate old saves.")]
        [SerializeField] private int schemaVersion = 1;

        [Tooltip("If true, settings auto-save when changed (debounced).")]
        [SerializeField] private bool autoSave = true;

        [Tooltip("Debounce window in seconds for auto-save.")]
        [SerializeField] private float autoSaveDebounceSeconds = 0.5f;

        [Tooltip("If true, the runtime initializes itself before the first scene loads.")]
        [SerializeField] private bool autoInitialize = true;

        [Tooltip("Seconds before an unconfirmed display-mode change auto-reverts.")]
        [SerializeField] private float displayChangeAutoRevertSeconds = 15f;

        [SerializeField] private List<SettingDefinition> definitions = new List<SettingDefinition>();

        /// <summary>The persistence key used by the active saver.</summary>
        public string SaveKey => saveKey;

        /// <summary>Schema version stored alongside saved data.</summary>
        public int SchemaVersion => schemaVersion;

        /// <summary>Whether settings should auto-save on change.</summary>
        public bool AutoSave => autoSave;

        /// <summary>The debounce window for auto-save, in seconds.</summary>
        public float AutoSaveDebounceSeconds => Mathf.Max(0.05f, autoSaveDebounceSeconds);

        /// <summary>Whether the runtime initializes before the first scene loads.</summary>
        public bool AutoInitialize => autoInitialize;

        /// <summary>Auto-revert window for display-mode changes, in seconds.</summary>
        public float DisplayChangeAutoRevertSeconds => Mathf.Max(1f, displayChangeAutoRevertSeconds);

        /// <summary>Read-only view of the registered setting definitions.</summary>
        public IReadOnlyList<SettingDefinition> Definitions => definitions;

        /// <summary>
        /// Look up a setting definition by id. Returns null if not registered.
        /// O(n); the runtime caches a dictionary on top of this list.
        /// </summary>
        public SettingDefinition Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < definitions.Count; i++)
            {
                if (definitions[i] != null && definitions[i].Id == id) return definitions[i];
            }
            return null;
        }

        /// <summary>
        /// Add a definition at runtime. Useful for programmatic setup or tests.
        /// In editor workflows, prefer authoring definitions directly on the asset.
        /// </summary>
        public void Add(SettingDefinition definition)
        {
            if (definition == null || string.IsNullOrEmpty(definition.Id)) return;
            if (Find(definition.Id) != null) return;
            definitions.Add(definition);
        }

        /// <summary>
        /// Resource path used by <see cref="Settings"/> to locate the default config asset.
        /// Path is relative to a <c>Resources/</c> folder anywhere in the project.
        /// </summary>
        public const string DefaultResourcePath = "Rinval/USM/DefaultSettingsConfig";
    }
}
