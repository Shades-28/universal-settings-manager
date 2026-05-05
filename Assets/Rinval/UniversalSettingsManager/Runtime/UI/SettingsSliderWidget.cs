using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Rinval.USM
{
    /// <summary>
    /// Two-way binding between a UI <see cref="Slider"/> and a Float (or Int) setting.
    /// Optionally writes the formatted value into a TMP text component.
    /// </summary>
    [AddComponentMenu("Rinval/USM/UI/Settings Slider Widget")]
    [RequireComponent(typeof(Slider))]
    public sealed class SettingsSliderWidget : SettingsWidget
    {
        [Tooltip("Optional TMP text that displays the current numeric value.")]
        [SerializeField] private TMP_Text valueText;

        [Tooltip("printf-style format used for the value text (e.g. '{0:0}' or '{0:0.00}').")]
        [SerializeField] private string valueFormat = "{0:0}";

        [Tooltip("Multiplier applied before display. Useful for showing 0..100 from a 0..1 setting.")]
        [SerializeField] private float displayMultiplier = 1f;

        private Slider slider;
        private bool suppress;
        private bool isInt;

        /// <inheritdoc/>
        protected override void OnBound(SettingDefinition def)
        {
            slider = GetComponent<Slider>();
            isInt = def.Type == SettingValueType.Int;
            if (isInt)
            {
                slider.wholeNumbers = true;
                slider.minValue = def.MinInt;
                slider.maxValue = def.MaxInt;
            }
            else
            {
                slider.wholeNumbers = false;
                slider.minValue = def.MinFloat;
                slider.maxValue = def.MaxFloat;
            }
            slider.onValueChanged.AddListener(OnUserSlide);
        }

        /// <inheritdoc/>
        protected override void OnDisable()
        {
            base.OnDisable();
            if (slider != null) slider.onValueChanged.RemoveListener(OnUserSlide);
        }

        /// <inheritdoc/>
        protected override void Refresh(SettingValue value)
        {
            if (slider == null) return;
            float v;
            switch (value.Type)
            {
                case SettingValueType.Float: v = value.AsFloat(); break;
                case SettingValueType.Int: v = value.AsInt(); break;
                default: return;
            }
            suppress = true;
            slider.value = v;
            UpdateValueText(v);
            suppress = false;
        }

        private void OnUserSlide(float v)
        {
            if (suppress) return;
            if (isInt) Settings.Set(settingId, Mathf.RoundToInt(v));
            else Settings.Set(settingId, v);
            UpdateValueText(v);
        }

        private void UpdateValueText(float v)
        {
            if (valueText == null) return;
            try { valueText.text = string.Format(valueFormat ?? "{0}", v * displayMultiplier); }
            catch { valueText.text = (v * displayMultiplier).ToString("0"); }
        }
    }
}
