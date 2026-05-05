#if USM_URP
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Rinval.USM
{
    /// <summary>
    /// Toggles individual URP <see cref="Volume"/> overrides (Bloom, Vignette,
    /// Depth of Field, Motion Blur, etc.) based on a Bool setting.
    /// </summary>
    /// <remarks>
    /// This component is only compiled when the URP package is present
    /// (the asmdef declares <c>USM_URP</c> as a version define).
    /// </remarks>
    [AddComponentMenu("Rinval/USM/Bindings/Settings Volume Binding (URP)")]
    public sealed class SettingsVolumeBinding : SettingsBindingBase
    {
        /// <summary>Which URP override to control.</summary>
        public enum OverrideKind
        {
            /// <summary>Bloom on/off.</summary>
            Bloom,
            /// <summary>Vignette on/off.</summary>
            Vignette,
            /// <summary>Depth of Field on/off.</summary>
            DepthOfField,
            /// <summary>Motion Blur on/off.</summary>
            MotionBlur,
        }

        [Tooltip("The Volume whose override to toggle. If null, uses the Volume on this GameObject.")]
        [SerializeField] private Volume volume;

        [Tooltip("Which post-processing override to control.")]
        [SerializeField] private OverrideKind kind = OverrideKind.Bloom;

        /// <inheritdoc/>
        protected override void OnApply(SettingValue value)
        {
            var v = volume != null ? volume : GetComponent<Volume>();
            if (v == null || v.profile == null) return;
            bool on = value.Type == SettingValueType.Bool ? value.AsBool()
                : value.Type == SettingValueType.Int ? value.AsInt() != 0
                : false;

            switch (kind)
            {
                case OverrideKind.Bloom:
                    if (v.profile.TryGet<Bloom>(out var bloom)) bloom.active = on;
                    break;
                case OverrideKind.Vignette:
                    if (v.profile.TryGet<Vignette>(out var vig)) vig.active = on;
                    break;
                case OverrideKind.DepthOfField:
                    if (v.profile.TryGet<DepthOfField>(out var dof)) dof.active = on;
                    break;
                case OverrideKind.MotionBlur:
                    if (v.profile.TryGet<MotionBlur>(out var mb)) mb.active = on;
                    break;
            }
        }
    }
}
#endif
