using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// While this component is enabled, override a setting to a fixed value for
    /// binding propagation. UI surfaces continue to display the player's chosen
    /// value; only bindings (camera FOV, mixer parameters, etc.) see the override.
    /// On disable or scene unload, the override is removed and the player value
    /// transparently re-applies.
    /// </summary>
    /// <remarks>
    /// Designed for cinematic levels that need to clamp FOV, gameplay scenes
    /// that need to force a specific volume mix, or tutorial scenes that lock
    /// a control sensitivity. The player can still see and edit the value in
    /// the settings menu while the override is active.
    /// </remarks>
    [AddComponentMenu("Rinval/USM/Bindings/Scene Setting Override")]
    public sealed class SceneSettingOverride : MonoBehaviour
    {
        [Tooltip("The setting id to override while this component is enabled.")]
        [SettingId]
        [SerializeField] private string settingId;

        [Tooltip("Value type. Match this to the setting's declared type.")]
        [SerializeField] private SettingValueType valueType = SettingValueType.Float;

        [SerializeField] private bool boolValue;
        [SerializeField] private int intValue;
        [SerializeField] private float floatValue;
        [SerializeField] private string stringValue;

        private bool pushed;

        private void OnEnable()
        {
            if (string.IsNullOrEmpty(settingId)) return;
            if (!Settings.IsInitialized) Settings.EnsureInitialized();
            switch (valueType)
            {
                case SettingValueType.Bool: Settings.PushOverride(settingId, boolValue); break;
                case SettingValueType.Int: Settings.PushOverride(settingId, intValue); break;
                case SettingValueType.Float: Settings.PushOverride(settingId, floatValue); break;
                case SettingValueType.String: Settings.PushOverride(settingId, stringValue); break;
                case SettingValueType.Option: Settings.PushOverride(settingId, intValue); break;
            }
            pushed = true;
        }

        private void OnDisable()
        {
            if (!pushed) return;
            Settings.PopOverride(settingId);
            pushed = false;
        }
    }
}
