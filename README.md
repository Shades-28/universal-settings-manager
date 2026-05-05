# Universal Settings Manager

> **Scene-aware settings for Unity 6 (URP). Set it once, works everywhere.**

> *Source available for portfolio / code-review purposes. Commercial licensing via Unity Asset Store (publication pending).*

Universal Settings Manager (USM) is a drop-in settings system. Change a value in the main menu — gameplay scenes pick it up automatically. Change it again in a pause-menu quick panel — the main menu stays in sync. Different `AudioMixer` per scene? Both stay synced. No `SettingsApplier` to drop in every scene. No "why doesn't audio work in my level" debugging.

## Features

- Scene-aware persistence
- Per-scene `AudioMixer` support
- Quality / resolution / fullscreen / vsync / target FPS
- Audio mixer volume groups (master, music, SFX, voice)
- Input remapping
- Localization key
- Accessibility (color-blind mode, font size, motion sickness reduction)
- Safe-area aware UI
- TMP-driven panel prefabs included

## Requirements

- Unity 2022.3 LTS or Unity 6 LTS
- TextMeshPro (auto-imported with Unity)
- URP (recommended; works with Built-in too)

## License

See `LICENSE-UNITY.md` for the Asset Store EULA scope. The contents of this GitHub repository are made available for portfolio and code-review purposes; all rights are reserved by Rinval Games.
