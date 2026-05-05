using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Toggles a <see cref="Light"/>'s shadow casting based on a Bool setting,
    /// or selects a shadow resolution from an Option setting.
    /// </summary>
    [AddComponentMenu("Rinval/USM/Bindings/Settings Light Binding")]
    public sealed class SettingsLightBinding : SettingsBindingBase
    {
        /// <summary>Modes the binding can apply to a light.</summary>
        public enum Mode
        {
            /// <summary>Toggle shadows on/off using a Bool setting.</summary>
            ShadowsOnOff,
            /// <summary>Select shadow resolution from an Option setting (Low/Medium/High/VeryHigh).</summary>
            ShadowResolution,
        }

        [Tooltip("Which light property the setting controls.")]
        [SerializeField] private Mode mode = Mode.ShadowsOnOff;

        [Tooltip("Light to drive. If null, uses the Light on this GameObject.")]
        [SerializeField] private Light target;

        /// <inheritdoc/>
        protected override void OnApply(SettingValue value)
        {
            var light = target != null ? target : GetComponent<Light>();
            if (light == null) return;
            switch (mode)
            {
                case Mode.ShadowsOnOff:
                    bool on = value.Type == SettingValueType.Bool ? value.AsBool()
                        : value.Type == SettingValueType.Int ? value.AsInt() != 0
                        : false;
                    light.shadows = on ? LightShadows.Soft : LightShadows.None;
                    break;
                case Mode.ShadowResolution:
                    int idx = value.Type == SettingValueType.Option ? value.AsOption()
                        : value.Type == SettingValueType.Int ? value.AsInt()
                        : 0;
                    light.shadowResolution = idx switch
                    {
                        0 => UnityEngine.Rendering.LightShadowResolution.Low,
                        1 => UnityEngine.Rendering.LightShadowResolution.Medium,
                        2 => UnityEngine.Rendering.LightShadowResolution.High,
                        _ => UnityEngine.Rendering.LightShadowResolution.VeryHigh,
                    };
                    break;
            }
        }
    }
}
