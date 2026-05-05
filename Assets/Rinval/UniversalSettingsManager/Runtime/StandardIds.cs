namespace Rinval.USM
{
    /// <summary>
    /// Canonical setting ids the package's built-in bindings and UI know about.
    /// Authoring a <see cref="SettingsConfig"/> with these ids enables the
    /// graphics applier, audio mixer wiring, and the demo UI to work out of the box.
    /// </summary>
    /// <remarks>
    /// Custom settings can use any string id you like; only these ids participate
    /// in the standard global applier.
    /// </remarks>
    public static class StandardIds
    {
        // Graphics
        /// <summary>Graphics: VSync on/off (Bool).</summary>
        public const string GraphicsVSync = "graphics.vsync";
        /// <summary>Graphics: FPS cap (Int; 0 = uncapped).</summary>
        public const string GraphicsFpsCap = "graphics.fpsCap";
        /// <summary>Graphics: Unity quality level index (Int).</summary>
        public const string GraphicsQualityLevel = "graphics.qualityLevel";
        /// <summary>Graphics: Fullscreen on/off (Bool).</summary>
        public const string GraphicsFullscreen = "graphics.fullscreen";
        /// <summary>Graphics: Window mode (Option, 0=Exclusive 1=Borderless 2=Maximized 3=Windowed).</summary>
        public const string GraphicsWindowMode = "graphics.windowMode";
        /// <summary>Graphics: Resolution width in pixels (Int).</summary>
        public const string GraphicsResolutionWidth = "graphics.resolutionWidth";
        /// <summary>Graphics: Resolution height in pixels (Int).</summary>
        public const string GraphicsResolutionHeight = "graphics.resolutionHeight";
        /// <summary>Graphics: Refresh rate in Hz (Int).</summary>
        public const string GraphicsRefreshRate = "graphics.refreshRate";
        /// <summary>Graphics: Render scale (Float, URP).</summary>
        public const string GraphicsRenderScale = "graphics.renderScale";
        /// <summary>Graphics: Gamma (Float).</summary>
        public const string GraphicsGamma = "graphics.gamma";
        /// <summary>Graphics: Shadows on/off (Bool).</summary>
        public const string GraphicsShadows = "graphics.shadows";
        /// <summary>Graphics: Anti-aliasing mode (Option).</summary>
        public const string GraphicsAntiAliasing = "graphics.antiAliasing";
        /// <summary>Graphics: Texture quality level (Option).</summary>
        public const string GraphicsTextureQuality = "graphics.textureQuality";
        /// <summary>Graphics: Bloom on/off (Bool).</summary>
        public const string GraphicsBloom = "graphics.bloom";
        /// <summary>Graphics: Vignette on/off (Bool).</summary>
        public const string GraphicsVignette = "graphics.vignette";
        /// <summary>Graphics: Depth of Field on/off (Bool).</summary>
        public const string GraphicsDepthOfField = "graphics.depthOfField";
        /// <summary>Graphics: Motion Blur on/off (Bool).</summary>
        public const string GraphicsMotionBlur = "graphics.motionBlur";
        /// <summary>Graphics: Ambient Occlusion on/off (Bool).</summary>
        public const string GraphicsAmbientOcclusion = "graphics.ambientOcclusion";
        /// <summary>Graphics: Draw distance / camera far clip plane (Float).</summary>
        public const string GraphicsDrawDistance = "graphics.drawDistance";
        /// <summary>Graphics: Field of view in degrees (Float).</summary>
        public const string GraphicsFov = "graphics.fov";

        // Audio
        /// <summary>Audio: Master volume (Float, 0..1).</summary>
        public const string AudioMaster = "audio.master";
        /// <summary>Audio: Music volume (Float, 0..1).</summary>
        public const string AudioMusic = "audio.music";
        /// <summary>Audio: SFX volume (Float, 0..1).</summary>
        public const string AudioSfx = "audio.sfx";
        /// <summary>Audio: Voice volume (Float, 0..1).</summary>
        public const string AudioVoice = "audio.voice";
        /// <summary>Audio: Master mute (Bool).</summary>
        public const string AudioMasterMute = "audio.masterMute";

        // Controls
        /// <summary>Controls: Mouse sensitivity X (Float).</summary>
        public const string ControlsMouseSensX = "controls.mouseSensX";
        /// <summary>Controls: Mouse sensitivity Y (Float).</summary>
        public const string ControlsMouseSensY = "controls.mouseSensY";
        /// <summary>Controls: Invert mouse Y (Bool).</summary>
        public const string ControlsMouseInvertY = "controls.mouseInvertY";
        /// <summary>Controls: Gamepad sensitivity (Float).</summary>
        public const string ControlsGamepadSens = "controls.gamepadSens";
        /// <summary>Controls: Gamepad invert Y (Bool).</summary>
        public const string ControlsGamepadInvertY = "controls.gamepadInvertY";
        /// <summary>Controls: Vibration on/off (Bool).</summary>
        public const string ControlsVibration = "controls.vibration";
        /// <summary>Controls: Vibration intensity (Float, 0..1).</summary>
        public const string ControlsVibrationIntensity = "controls.vibrationIntensity";

        // Accessibility
        /// <summary>Accessibility: Colorblind mode (Option, 0=Off 1=Protan 2=Deutan 3=Tritan).</summary>
        public const string AccessibilityColorblind = "accessibility.colorblind";
        /// <summary>Accessibility: Subtitle size (Option, 0=S 1=M 2=L 3=XL).</summary>
        public const string AccessibilitySubtitleSize = "accessibility.subtitleSize";
        /// <summary>Accessibility: Screen shake intensity (Option, 0=Off 1=Reduced 2=Full).</summary>
        public const string AccessibilityScreenShake = "accessibility.screenShake";
        /// <summary>Accessibility: High contrast UI (Bool).</summary>
        public const string AccessibilityHighContrast = "accessibility.highContrast";
        /// <summary>Accessibility: Text-to-speech enabled (Bool, hook only — no engine included).</summary>
        public const string AccessibilityTts = "accessibility.tts";
    }
}
