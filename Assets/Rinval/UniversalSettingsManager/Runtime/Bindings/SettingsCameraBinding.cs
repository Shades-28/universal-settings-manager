using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Drives a <see cref="Camera"/>'s field of view from a Float setting.
    /// Place on the camera (or any GameObject) and assign the target camera.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    [AddComponentMenu("Rinval/USM/Bindings/Settings Camera Binding")]
    public sealed class SettingsCameraBinding : SettingsBindingBase
    {
        [Tooltip("The camera to drive. If null, uses the camera on this GameObject.")]
        [SerializeField] private Camera target;

        /// <inheritdoc/>
        protected override void OnApply(SettingValue value)
        {
            var cam = target != null ? target : GetComponent<Camera>();
            if (cam == null) return;
            float fov = value.Type == SettingValueType.Float ? value.AsFloat()
                : value.Type == SettingValueType.Int ? value.AsInt()
                : cam.fieldOfView;
            cam.fieldOfView = Mathf.Clamp(fov, 1f, 179f);
        }
    }
}
