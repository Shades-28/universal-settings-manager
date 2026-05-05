using System;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Base MonoBehaviour for components that subscribe to a single setting and
    /// apply its value to a scene object (camera FOV, mixer parameter, etc.).
    /// </summary>
    /// <remarks>
    /// Bindings auto-attach on <c>OnEnable</c>, auto-detach on <c>OnDisable</c>,
    /// and re-apply whenever any scene loads (so values are correct in newly
    /// streamed scenes without the developer doing anything). Subclasses
    /// implement <see cref="OnApply"/>.
    /// </remarks>
    public abstract class SettingsBindingBase : MonoBehaviour
    {
        [Tooltip("The setting id to subscribe to. Pick from the dropdown in the inspector.")]
        [SettingId]
        [SerializeField] protected string settingId;

        [Tooltip("If true, the value applies on Start in addition to OnEnable. Useful for systems that initialize in Awake.")]
        [SerializeField] private bool applyOnStart = true;

        [Tooltip("If true, the value re-applies on every scene load (recommended).")]
        [SerializeField] private bool applyOnSceneLoad = true;

        private bool subscribed;
        private Action<SettingValue> cachedHandler;

        /// <summary>The setting id this binding listens to.</summary>
        public string SettingId => settingId;

        /// <summary>Subclasses override to push the value to whatever Unity object they manage.</summary>
        protected abstract void OnApply(SettingValue value);

        /// <summary>Apply the current effective value once.</summary>
        protected void ApplyNow()
        {
            if (string.IsNullOrEmpty(settingId)) return;
            if (!Settings.IsInitialized) Settings.EnsureInitialized();
            var value = Settings.GetRaw(settingId);
            if (value.IsNone) return;
            try
            {
                OnApply(value);
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
        }

        /// <inheritdoc cref="MonoBehaviour"/>
        protected virtual void OnEnable()
        {
            Subscribe();
            ApplyNow();
        }

        /// <inheritdoc cref="MonoBehaviour"/>
        protected virtual void Start()
        {
            if (applyOnStart) ApplyNow();
        }

        /// <inheritdoc cref="MonoBehaviour"/>
        protected virtual void OnDisable()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (subscribed || string.IsNullOrEmpty(settingId)) return;
            if (!Settings.IsInitialized) Settings.EnsureInitialized();
            // Cache once so repeated enable/disable cycles don't allocate.
            if (cachedHandler == null) cachedHandler = OnRawChanged;
            Settings.OnChanged<SettingValue>(settingId, cachedHandler);
            if (applyOnSceneLoad) Settings.SceneReapply += OnSceneReapply;
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!subscribed) return;
            Settings.OffChanged<SettingValue>(settingId, cachedHandler);
            if (applyOnSceneLoad) Settings.SceneReapply -= OnSceneReapply;
            subscribed = false;
        }

        private void OnRawChanged(SettingValue _) => ApplyNow();

        private void OnSceneReapply() => ApplyNow();
    }
}
