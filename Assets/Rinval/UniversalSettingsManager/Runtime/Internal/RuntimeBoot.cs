using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Static initializer that boots the settings runtime before the first scene
    /// is fully loaded. Resolution, quality preset, and fullscreen mode therefore
    /// apply on the first frame instead of one frame later.
    /// </summary>
    /// <remarks>
    /// In the Editor, the static <see cref="Settings"/> state survives domain reloads
    /// without "Enter Play Mode Options" disabled. <see cref="ResetBeforeSceneLoad"/>
    /// runs on <see cref="RuntimeInitializeLoadType.SubsystemRegistration"/> (the
    /// earliest hook) and clears any stale runtime state so the next Play session
    /// starts from a known-clean state.
    /// </remarks>
    internal static class RuntimeBoot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetBeforeSceneLoad()
        {
            // Clear stale state from a previous Play session (Editor domain reload).
            Settings.ResetForDomainReload();
            GlobalSettingsApplier.Reset();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Boot()
        {
            // Look up a config from Resources so the runtime knows whether to auto-init.
            // If the user has not authored a config, the facade will lazily create an
            // empty in-memory one on first access.
            var config = Resources.Load<SettingsConfig>(SettingsConfig.DefaultResourcePath);
            if (config != null && !config.AutoInitialize) return;
            Settings.EnsureInitialized();
            GlobalSettingsApplier.Subscribe();
        }
    }
}
