using UnityEngine;
using UnityEngine.Audio;

namespace Rinval.USM
{
    /// <summary>
    /// Subscribes a single AudioMixer exposed parameter to a setting id.
    /// Linear slider values (0..1) are converted to dB on the standard
    /// perceptual curve: <c>dB = log10(max(value, 0.0001)) * 20</c>, with
    /// values at or below 0 mapped to <c>-80 dB</c> (silent).
    /// </summary>
    /// <remarks>
    /// Different scenes can reference different mixer assets and all stay in sync,
    /// because each scene's binding subscribes to the same global setting id.
    /// Place this component on a GameObject in the scene that uses the mixer.
    /// </remarks>
    [AddComponentMenu("Rinval/USM/Bindings/Settings Mixer Binding")]
    public sealed class SettingsMixerBinding : SettingsBindingBase
    {
        /// <summary>The AudioMixer asset whose parameter to drive.</summary>
        [Tooltip("The AudioMixer asset whose exposed parameter you want to drive.")]
        [SerializeField] private AudioMixer mixer;

        /// <summary>The exposed parameter name on the mixer (set via the mixer inspector).</summary>
        [Tooltip("The exposed parameter name. Set on the mixer with right-click > Expose to script.")]
        [SerializeField] private string exposedParameter;

        /// <summary>Floor in dB used when the slider is at zero. Default -80 dB (silent).</summary>
        [Tooltip("dB floor when the slider is at 0. Standard value is -80.")]
        [SerializeField] private float silentDb = -80f;

        /// <summary>Ceiling in dB used when the slider is at maximum. Default 0 dB.</summary>
        [Tooltip("dB ceiling when the slider is at its maximum (typically 1.0 or 100).")]
        [SerializeField] private float fullDb = 0f;

        /// <summary>If your slider runs 0..100 (instead of 0..1), set this to 100.</summary>
        [Tooltip("The maximum input value. Set to 1 for 0..1 sliders, 100 for 0..100 sliders.")]
        [SerializeField] private float inputMax = 1f;

        /// <inheritdoc/>
        protected override void OnApply(SettingValue value)
        {
            if (mixer == null || string.IsNullOrEmpty(exposedParameter)) return;
            float linear = value.Type == SettingValueType.Float ? value.AsFloat()
                : value.Type == SettingValueType.Int ? value.AsInt()
                : 0f;
            float t = inputMax <= 0f ? 0f : Mathf.Clamp01(linear / inputMax);
            // Standard perceptual curve: dB = 20 * log10(t), with a silent floor.
            float db = t <= 0.0001f ? silentDb : Mathf.Max(silentDb, Mathf.Log10(t) * 20f);
            db = Mathf.Min(db, fullDb);
            mixer.SetFloat(exposedParameter, db);
        }
    }
}
