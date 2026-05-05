using UnityEngine;
using UnityEngine.UI;

namespace Rinval.USM
{
    /// <summary>
    /// Two-way binding between a UI <see cref="Toggle"/> and a Bool setting.
    /// </summary>
    [AddComponentMenu("Rinval/USM/UI/Settings Toggle Widget")]
    [RequireComponent(typeof(Toggle))]
    public sealed class SettingsToggleWidget : SettingsWidget
    {
        private Toggle toggle;
        private bool suppress;

        /// <inheritdoc/>
        protected override void OnBound(SettingDefinition def)
        {
            toggle = GetComponent<Toggle>();
            toggle.onValueChanged.AddListener(OnUserToggle);
        }

        /// <inheritdoc/>
        protected override void OnDisable()
        {
            base.OnDisable();
            if (toggle != null) toggle.onValueChanged.RemoveListener(OnUserToggle);
        }

        /// <inheritdoc/>
        protected override void Refresh(SettingValue value)
        {
            if (toggle == null) return;
            bool on;
            switch (value.Type)
            {
                case SettingValueType.Bool: on = value.AsBool(); break;
                case SettingValueType.Int: on = value.AsInt() != 0; break;
                case SettingValueType.Option: on = value.AsOption() != 0; break;
                default: return;
            }
            suppress = true;
            toggle.isOn = on;
            suppress = false;
        }

        private void OnUserToggle(bool v)
        {
            if (suppress) return;
            Settings.Set(settingId, v);
        }
    }
}
