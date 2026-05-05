using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Two-way binding between a TMP <see cref="TMP_Dropdown"/> and an Option setting.
    /// </summary>
    [AddComponentMenu("Rinval/USM/UI/Settings Dropdown Widget")]
    [RequireComponent(typeof(TMP_Dropdown))]
    public sealed class SettingsDropdownWidget : SettingsWidget
    {
        private TMP_Dropdown dropdown;
        private bool suppress;

        /// <inheritdoc/>
        protected override void OnBound(SettingDefinition def)
        {
            dropdown = GetComponent<TMP_Dropdown>();
            dropdown.ClearOptions();
            var labels = new List<string>(def.OptionLabels);
            dropdown.AddOptions(labels);
            dropdown.onValueChanged.AddListener(OnUserChange);
        }

        /// <inheritdoc/>
        protected override void OnDisable()
        {
            base.OnDisable();
            if (dropdown != null) dropdown.onValueChanged.RemoveListener(OnUserChange);
        }

        /// <inheritdoc/>
        protected override void Refresh(SettingValue value)
        {
            if (dropdown == null) return;
            int idx;
            switch (value.Type)
            {
                case SettingValueType.Option: idx = value.AsOption(); break;
                case SettingValueType.Int: idx = value.AsInt(); break;
                default: return;
            }
            suppress = true;
            dropdown.SetValueWithoutNotify(Mathf.Clamp(idx, 0, Mathf.Max(0, dropdown.options.Count - 1)));
            suppress = false;
        }

        private void OnUserChange(int idx)
        {
            if (suppress) return;
            Settings.Set(settingId, idx);
        }
    }
}
