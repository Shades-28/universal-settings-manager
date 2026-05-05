# Universal Settings Manager

**Scene-aware settings for Unity 6 (URP). Set it once, works everywhere.**

Universal Settings Manager (USM) is a drop-in settings system. Change a value in the main menu — gameplay scenes pick it up automatically. Change it again in a pause-menu quick panel — the main menu stays in sync. Different `AudioMixer` per scene? Both stay synced. No `SettingsApplier` to drop in every scene. No "why doesn't audio work in my level" debugging.

## Requirements

- Unity 2022.3 LTS or Unity 6 LTS
- TextMeshPro (auto-imported with Unity)
- New Input System for control bindings (rebinding is a separate package)
- URP for post-processing settings (Built-In RP supported for non-rendering settings)

## Quick start

1. **Create the config:** *Rinval > USM > Create Default Settings Config*
2. **Build the prefabs:** *Rinval > USM > Build Default Prefabs*
3. **Drop `SettingsMenu.prefab`** into a Canvas in your menu scene.
4. **In gameplay scenes** add binding components to whatever scene objects should react: `SettingsMixerBinding` on the AudioMixer host, `SettingsCameraBinding` on the camera, `SettingsVolumeBinding` on the post-process Volume, etc.

That's it. The system auto-loads on `BeforeSceneLoad` so resolution and quality apply on the first frame. Bindings re-apply on every scene load with no further wiring.

## The runtime API

```csharp
using Rinval.USM;

// Read
float sens = Settings.Get<float>("controls.mouseSensX");
bool shadowsOn = Settings.Get<bool>("graphics.shadows");

// Write — auto-propagates to all bindings, all open UIs, and saves
Settings.Set("controls.mouseSensX", 0.8f);

// Subscribe to changes
var sub = Settings.OnChanged<float>("graphics.fov", fov => playerCamera.fieldOfView = fov);
sub.Dispose(); // unsubscribe

// Live preview (apply/revert UI flow)
Settings.SetTransient("graphics.resolution", value);
Settings.Confirm();   // commit + save
Settings.Revert();    // restore last committed

// Per-scene override (cinematic clamps FOV)
Settings.PushOverride("graphics.fov", 50f);
// ... when the cinematic ends:
Settings.PopOverride("graphics.fov");

// Reset
Settings.ResetCategory(SettingCategory.Audio);
Settings.ResetAll();

// Persistence
Settings.Save();             // immediate (auto-save runs on debounce)
string json = Settings.ExportJson();
Settings.ImportJson(json);
```

## Standard setting ids

The package defines canonical ids in `StandardIds`:

| Category | Examples |
|---|---|
| Graphics | `graphics.vsync`, `graphics.fpsCap`, `graphics.qualityLevel`, `graphics.fullscreen`, `graphics.resolutionWidth`, `graphics.renderScale`, `graphics.gamma`, `graphics.shadows`, `graphics.bloom`, ... |
| Audio | `audio.master`, `audio.music`, `audio.sfx`, `audio.voice`, `audio.masterMute` |
| Controls | `controls.mouseSensX`, `controls.mouseSensY`, `controls.mouseInvertY`, `controls.gamepadSens`, `controls.vibration` |
| Accessibility | `accessibility.colorblind`, `accessibility.subtitleSize`, `accessibility.screenShake`, `accessibility.highContrast`, `accessibility.tts` |

You can use any custom id you like; only these participate in the standard global applier.

## Bindings

Drop these components into scenes to bind objects to settings without code:

- **`SettingsBinding`** — generic. UnityEvent fires with the new value.
- **`SettingsMixerBinding`** — drives an exposed AudioMixer parameter.
- **`SettingsCameraBinding`** — drives camera FOV.
- **`SettingsLightBinding`** — toggles shadows or sets shadow resolution.
- **`SettingsVolumeBinding`** *(URP only)* — toggles a Bloom/Vignette/DoF/MotionBlur override on a Volume.
- **`SceneSettingOverride`** — per-scene override; UI shows player value, bindings see the override.

## What this package is **not**

- Not for HDRP (URP only for post-processing settings)
- Not for the old Input Manager (New Input System only for controls)
- Not an input-rebinding system (that's a separate package)
- Not a UI Toolkit panel (uGUI + TextMeshPro only)

For broader feature coverage at a higher price, see *Settings Generator* by Kamgam.

## Support

Email: [your-support-email]
Docs: see `Documentation~/manual.md` shipped in this package.
