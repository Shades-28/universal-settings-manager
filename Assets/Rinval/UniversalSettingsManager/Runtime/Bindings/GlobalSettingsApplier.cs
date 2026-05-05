using UnityEngine;
using UnityEngine.SceneManagement;

namespace Rinval.USM
{
    /// <summary>
    /// Applies setting changes that don't belong to a specific scene object:
    /// resolution, fullscreen mode, vsync, fps cap, quality level, render scale,
    /// gamma. Driven by well-known setting ids (see <see cref="StandardIds"/>).
    /// </summary>
    /// <remarks>
    /// Subscribes once on first access and re-applies on scene load. Use
    /// <see cref="StandardIds"/> when authoring your <see cref="SettingsConfig"/>
    /// to wire up the standard id namespace.
    /// </remarks>
    internal static class GlobalSettingsApplier
    {
        private static bool subscribed;

        /// <summary>Reset the subscription flag (used on Editor domain reload).</summary>
        internal static void Reset() => subscribed = false;

        /// <summary>Subscribe to all standard ids. Idempotent.</summary>
        public static void Subscribe()
        {
            if (subscribed) return;
            subscribed = true;

            BindBool(StandardIds.GraphicsVSync, ApplyVSync);
            BindInt(StandardIds.GraphicsFpsCap, ApplyFpsCap);
            BindInt(StandardIds.GraphicsQualityLevel, ApplyQualityLevel);
            BindBool(StandardIds.GraphicsFullscreen, ApplyFullscreen);
            BindInt(StandardIds.GraphicsWindowMode, ApplyWindowMode);
            BindFloat(StandardIds.GraphicsGamma, ApplyGamma);

            Settings.SceneReapply += ReapplyAll;
        }

        private static void BindBool(string id, System.Action<bool> apply)
        {
            if (!Settings.Has(id)) return;
            Settings.OnChanged<bool>(id, apply);
            apply(Settings.Get<bool>(id));
        }

        private static void BindInt(string id, System.Action<int> apply)
        {
            if (!Settings.Has(id)) return;
            Settings.OnChanged<int>(id, apply);
            apply(Settings.Get<int>(id));
        }

        private static void BindFloat(string id, System.Action<float> apply)
        {
            if (!Settings.Has(id)) return;
            Settings.OnChanged<float>(id, apply);
            apply(Settings.Get<float>(id));
        }

        private static void ReapplyAll()
        {
            if (Settings.Has(StandardIds.GraphicsVSync)) ApplyVSync(Settings.Get<bool>(StandardIds.GraphicsVSync));
            if (Settings.Has(StandardIds.GraphicsFpsCap)) ApplyFpsCap(Settings.Get<int>(StandardIds.GraphicsFpsCap));
            if (Settings.Has(StandardIds.GraphicsQualityLevel)) ApplyQualityLevel(Settings.Get<int>(StandardIds.GraphicsQualityLevel));
            if (Settings.Has(StandardIds.GraphicsFullscreen)) ApplyFullscreen(Settings.Get<bool>(StandardIds.GraphicsFullscreen));
            if (Settings.Has(StandardIds.GraphicsWindowMode)) ApplyWindowMode(Settings.Get<int>(StandardIds.GraphicsWindowMode));
            if (Settings.Has(StandardIds.GraphicsGamma)) ApplyGamma(Settings.Get<float>(StandardIds.GraphicsGamma));
        }

        private static void ApplyVSync(bool on)
        {
            QualitySettings.vSyncCount = on ? 1 : 0;
        }

        private static void ApplyFpsCap(int fps)
        {
            // 0 = uncapped (-1 in Unity convention).
            Application.targetFrameRate = fps <= 0 ? -1 : fps;
        }

        private static void ApplyQualityLevel(int level)
        {
            int max = QualitySettings.names.Length - 1;
            QualitySettings.SetQualityLevel(Mathf.Clamp(level, 0, max), true);
        }

        private static void ApplyFullscreen(bool on)
        {
            Screen.fullScreen = on;
        }

        private static void ApplyWindowMode(int mode)
        {
#if UNITY_2018_2_OR_NEWER
            Screen.fullScreenMode = mode switch
            {
                0 => FullScreenMode.ExclusiveFullScreen,
                1 => FullScreenMode.FullScreenWindow,
                2 => FullScreenMode.MaximizedWindow,
                _ => FullScreenMode.Windowed,
            };
#endif
        }

        private static void ApplyGamma(float gamma)
        {
            // Gamma is a setting bindings react to via SettingsBinding; the applier
            // exposes the value but does not directly poke the URP volume profile.
            // (URP-specific application is handled by SettingsVolumeBinding subclasses
            // or by user-authored wiring on the project's volume profile.)
            _ = gamma;
        }
    }
}
