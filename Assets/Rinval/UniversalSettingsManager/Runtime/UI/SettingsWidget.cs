using System;
using TMPro;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Base class for UI widgets that read and write a single setting by id.
    /// Concrete widgets (slider, toggle, dropdown, stepper) inherit from this.
    /// </summary>
    /// <remarks>
    /// Widgets are designed to be self-contained: drop one onto a UI prefab,
    /// pick a setting id, and the widget handles label, value display, two-way
    /// binding, and live updates from any other UI surface or gameplay write.
    /// </remarks>
    public abstract class SettingsWidget : MonoBehaviour
    {
        [Tooltip("The setting id this widget reads and writes.")]
        [SettingId]
        [SerializeField] protected string settingId;

        [Tooltip("Optional label override. If empty, uses the setting's DisplayName.")]
        [SerializeField] protected string labelOverride;

        [Tooltip("Label text component (TMP). Auto-populated from the setting's DisplayName.")]
        [SerializeField] protected TMP_Text labelText;

        private bool subscribed;
        private Action<SettingValue> cachedHandler;

        /// <summary>The setting id this widget binds to.</summary>
        public string SettingId
        {
            get => settingId;
            set
            {
                if (settingId == value) return;
                Unsubscribe();
                settingId = value;
                if (isActiveAndEnabled) Subscribe();
            }
        }

        /// <summary>Resolved label text (override if set, else display name from definition, else id).</summary>
        protected string ResolvedLabel
        {
            get
            {
                if (!string.IsNullOrEmpty(labelOverride)) return labelOverride;
                var def = Settings.GetDefinition(settingId);
                return def != null ? def.DisplayName : settingId ?? string.Empty;
            }
        }

        /// <summary>Push the current setting value into the widget UI.</summary>
        protected abstract void Refresh(SettingValue value);

        /// <summary>Override to populate widget-specific UI bits when the binding is established.</summary>
        protected virtual void OnBound(SettingDefinition def) { }

        /// <inheritdoc cref="MonoBehaviour"/>
        protected virtual void OnEnable() => Subscribe();

        /// <inheritdoc cref="MonoBehaviour"/>
        protected virtual void OnDisable() => Unsubscribe();

        private void Subscribe()
        {
            if (subscribed) return;
            if (string.IsNullOrEmpty(settingId)) return;
            if (!Settings.IsInitialized) Settings.EnsureInitialized();
            var def = Settings.GetDefinition(settingId);
            if (def == null)
            {
                Debug.LogWarning($"[USM] Widget '{name}' references unknown setting id '{settingId}'.", this);
                return;
            }
            if (labelText != null) labelText.text = ResolvedLabel;
            OnBound(def);
            if (cachedHandler == null) cachedHandler = Refresh;
            Settings.OnChanged<SettingValue>(settingId, cachedHandler);
            Refresh(Settings.GetRaw(settingId));
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!subscribed) return;
            Settings.OffChanged<SettingValue>(settingId, cachedHandler);
            subscribed = false;
        }
    }
}
