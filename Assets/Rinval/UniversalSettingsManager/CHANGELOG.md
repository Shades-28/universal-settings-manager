# Changelog

All notable changes to Universal Settings Manager are documented here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - Unreleased

Initial release.

### Added

- Static `Settings` facade with `Get`, `Set`, `SetTransient`, `Confirm`, `Revert`, `OnChanged`, `PushOverride`, `PopOverride`, `Save`, `Load`, `ExportJson`, `ImportJson`, `ResetCategory`, `ResetAll`.
- `SettingsConfig` ScriptableObject with author-time setting definitions (`bool`, `int`, `float`, `string`, `option`).
- Automatic boot on `RuntimeInitializeLoadType.BeforeSceneLoad`; resolution and quality applied on the first frame.
- Scene-aware bindings: `SettingsBinding`, `SettingsMixerBinding`, `SettingsCameraBinding`, `SettingsLightBinding`, `SettingsVolumeBinding` (URP), `SceneSettingOverride`.
- `DisplayModeApplier` with 15-second auto-revert for resolution/window-mode changes.
- UI widgets: `SettingsToggleWidget`, `SettingsSliderWidget`, `SettingsDropdownWidget`, `SettingsResolutionDropdown`.
- `SettingsView` controller with tabs, apply/revert/reset, auto-revert banner.
- `QuickSettingsPanel` for pause-menu use.
- `SettingsTheme` ScriptableObject for runtime theme swap (high-contrast support).
- Editor tools: `SettingId` attribute + property drawer, `SettingsConfig` validator inspector, default-config bootstrap menu, default-prefabs builder.
- PlayerPrefs default saver, JSON export/import.
- Standard id constants in `StandardIds` for all canonical settings.
- Demo sample scripts under `Samples~/Demo/`.
- `graphics.fov` standard id (Float, range 40..110, default 70).

### Internal

- `SettingValueType.None` sentinel for unregistered ids; runtime returns `SettingValue.None` instead of zero-typed defaults.
- One-shot warning logged per unknown setting id reached via `Settings.Get`/`Set`/`SetTransient`/`PushOverride`.
- Float change-detection uses an epsilon (`1e-5`) to prevent UI thrash on slider drags.
- `SettingsView.OnClose` now reverts unconfirmed transients (instead of silently confirming) and clears any pending display-mode countdown.
- Resolution dropdown writes width/height/refresh atomically via `SetTransient` + `Confirm`.
- Editor domain-reload no longer leaks stale runtime state across Play sessions (`SubsystemRegistration` reset hook).
- Saved schema version mismatch is logged informationally on load.
- Bindings cache their change handler once instead of per-enable to avoid GC churn.
- Single namespace `Rinval.USM` for runtime, editor, and sample code.
