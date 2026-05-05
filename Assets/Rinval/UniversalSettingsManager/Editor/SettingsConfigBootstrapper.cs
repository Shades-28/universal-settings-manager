using System.IO;
using UnityEditor;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Editor menu items to create the default <see cref="SettingsConfig"/> at the
    /// canonical Resources path and to seed it with the standard set of definitions.
    /// </summary>
    internal static class SettingsConfigBootstrapper
    {
        private const string ConfigFolder = "Assets/Rinval/UniversalSettingsManager/Resources/Rinval/USM";
        private const string ConfigPath = ConfigFolder + "/DefaultSettingsConfig.asset";

        [MenuItem("Rinval/USM/Create Default Settings Config", priority = 0)]
        public static void CreateDefaultConfig()
        {
            if (!AssetDatabase.IsValidFolder(ConfigFolder))
            {
                Directory.CreateDirectory(ConfigFolder);
                AssetDatabase.Refresh();
            }

            var existing = AssetDatabase.LoadAssetAtPath<SettingsConfig>(ConfigPath);
            if (existing != null)
            {
                EditorUtility.DisplayDialog("USM", $"Default settings config already exists at:\n{ConfigPath}", "OK");
                Selection.activeObject = existing;
                EditorGUIUtility.PingObject(existing);
                return;
            }

            var asset = ScriptableObject.CreateInstance<SettingsConfig>();
            SeedStandardDefinitions(asset);
            AssetDatabase.CreateAsset(asset, ConfigPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
            EditorUtility.DisplayDialog("USM",
                "Default settings config created.\n\n" +
                "It is loaded automatically at runtime from Resources.\n\n" +
                "Edit it to add or remove settings for your game.",
                "OK");
        }

        [MenuItem("Rinval/USM/Open Default Settings Config", priority = 1)]
        public static void OpenDefaultConfig()
        {
            var existing = AssetDatabase.LoadAssetAtPath<SettingsConfig>(ConfigPath);
            if (existing == null)
            {
                if (EditorUtility.DisplayDialog("USM", "No default config exists. Create one now?", "Create", "Cancel"))
                {
                    CreateDefaultConfig();
                }
                return;
            }
            Selection.activeObject = existing;
            EditorGUIUtility.PingObject(existing);
        }

        /// <summary>Populate a config with the standard set of setting definitions.</summary>
        public static void SeedStandardDefinitions(SettingsConfig asset)
        {
            // Graphics
            asset.Add(new SettingDefinition(StandardIds.GraphicsVSync, SettingValueType.Bool, SettingValue.Bool(true), SettingCategory.Graphics, "VSync"));
            asset.Add(new SettingDefinition(StandardIds.GraphicsFpsCap, SettingValueType.Option, SettingValue.Option(2), SettingCategory.Graphics, "FPS Cap")
                .WithOptions("Uncapped", "30", "60", "120", "144", "240"));
            asset.Add(new SettingDefinition(StandardIds.GraphicsQualityLevel, SettingValueType.Option, SettingValue.Option(2), SettingCategory.Graphics, "Quality")
                .WithOptions("Low", "Medium", "High", "Ultra"));
            asset.Add(new SettingDefinition(StandardIds.GraphicsFullscreen, SettingValueType.Bool, SettingValue.Bool(true), SettingCategory.Graphics, "Fullscreen"));
            asset.Add(new SettingDefinition(StandardIds.GraphicsWindowMode, SettingValueType.Option, SettingValue.Option(1), SettingCategory.Graphics, "Window Mode")
                .WithOptions("Exclusive Fullscreen", "Borderless Window", "Maximized Window", "Windowed"));
            asset.Add(new SettingDefinition(StandardIds.GraphicsResolutionWidth, SettingValueType.Int, SettingValue.Int(1920), SettingCategory.Graphics, "Resolution Width")
                .WithIntRange(640, 7680));
            asset.Add(new SettingDefinition(StandardIds.GraphicsResolutionHeight, SettingValueType.Int, SettingValue.Int(1080), SettingCategory.Graphics, "Resolution Height")
                .WithIntRange(480, 4320));
            asset.Add(new SettingDefinition(StandardIds.GraphicsRefreshRate, SettingValueType.Int, SettingValue.Int(60), SettingCategory.Graphics, "Refresh Rate")
                .WithIntRange(24, 360));
            asset.Add(new SettingDefinition(StandardIds.GraphicsRenderScale, SettingValueType.Float, SettingValue.Float(1f), SettingCategory.Graphics, "Render Scale")
                .WithFloatRange(0.5f, 2f));
            asset.Add(new SettingDefinition(StandardIds.GraphicsGamma, SettingValueType.Float, SettingValue.Float(0f), SettingCategory.Graphics, "Gamma")
                .WithFloatRange(-1f, 1f));
            asset.Add(new SettingDefinition(StandardIds.GraphicsShadows, SettingValueType.Bool, SettingValue.Bool(true), SettingCategory.Graphics, "Shadows"));
            asset.Add(new SettingDefinition(StandardIds.GraphicsAntiAliasing, SettingValueType.Option, SettingValue.Option(1), SettingCategory.Graphics, "Anti-Aliasing")
                .WithOptions("None", "FXAA", "SMAA", "TAA"));
            asset.Add(new SettingDefinition(StandardIds.GraphicsTextureQuality, SettingValueType.Option, SettingValue.Option(0), SettingCategory.Graphics, "Texture Quality")
                .WithOptions("Full", "Half", "Quarter", "Eighth"));
            asset.Add(new SettingDefinition(StandardIds.GraphicsBloom, SettingValueType.Bool, SettingValue.Bool(true), SettingCategory.Graphics, "Bloom"));
            asset.Add(new SettingDefinition(StandardIds.GraphicsVignette, SettingValueType.Bool, SettingValue.Bool(true), SettingCategory.Graphics, "Vignette"));
            asset.Add(new SettingDefinition(StandardIds.GraphicsDepthOfField, SettingValueType.Bool, SettingValue.Bool(true), SettingCategory.Graphics, "Depth of Field"));
            asset.Add(new SettingDefinition(StandardIds.GraphicsMotionBlur, SettingValueType.Bool, SettingValue.Bool(false), SettingCategory.Graphics, "Motion Blur"));
            asset.Add(new SettingDefinition(StandardIds.GraphicsAmbientOcclusion, SettingValueType.Bool, SettingValue.Bool(true), SettingCategory.Graphics, "Ambient Occlusion"));
            asset.Add(new SettingDefinition(StandardIds.GraphicsDrawDistance, SettingValueType.Float, SettingValue.Float(1000f), SettingCategory.Graphics, "Draw Distance")
                .WithFloatRange(50f, 5000f));
            asset.Add(new SettingDefinition(StandardIds.GraphicsFov, SettingValueType.Float, SettingValue.Float(70f), SettingCategory.Graphics, "Field of View")
                .WithFloatRange(40f, 110f));

            // Audio
            asset.Add(new SettingDefinition(StandardIds.AudioMaster, SettingValueType.Float, SettingValue.Float(0.8f), SettingCategory.Audio, "Master Volume")
                .WithFloatRange(0f, 1f));
            asset.Add(new SettingDefinition(StandardIds.AudioMusic, SettingValueType.Float, SettingValue.Float(0.7f), SettingCategory.Audio, "Music Volume")
                .WithFloatRange(0f, 1f));
            asset.Add(new SettingDefinition(StandardIds.AudioSfx, SettingValueType.Float, SettingValue.Float(0.9f), SettingCategory.Audio, "SFX Volume")
                .WithFloatRange(0f, 1f));
            asset.Add(new SettingDefinition(StandardIds.AudioVoice, SettingValueType.Float, SettingValue.Float(0.9f), SettingCategory.Audio, "Voice Volume")
                .WithFloatRange(0f, 1f));
            asset.Add(new SettingDefinition(StandardIds.AudioMasterMute, SettingValueType.Bool, SettingValue.Bool(false), SettingCategory.Audio, "Mute Audio"));

            // Controls
            asset.Add(new SettingDefinition(StandardIds.ControlsMouseSensX, SettingValueType.Float, SettingValue.Float(1f), SettingCategory.Controls, "Mouse Sensitivity X")
                .WithFloatRange(0.1f, 5f));
            asset.Add(new SettingDefinition(StandardIds.ControlsMouseSensY, SettingValueType.Float, SettingValue.Float(1f), SettingCategory.Controls, "Mouse Sensitivity Y")
                .WithFloatRange(0.1f, 5f));
            asset.Add(new SettingDefinition(StandardIds.ControlsMouseInvertY, SettingValueType.Bool, SettingValue.Bool(false), SettingCategory.Controls, "Invert Mouse Y"));
            asset.Add(new SettingDefinition(StandardIds.ControlsGamepadSens, SettingValueType.Float, SettingValue.Float(1f), SettingCategory.Controls, "Gamepad Sensitivity")
                .WithFloatRange(0.1f, 5f));
            asset.Add(new SettingDefinition(StandardIds.ControlsGamepadInvertY, SettingValueType.Bool, SettingValue.Bool(false), SettingCategory.Controls, "Invert Gamepad Y"));
            asset.Add(new SettingDefinition(StandardIds.ControlsVibration, SettingValueType.Bool, SettingValue.Bool(true), SettingCategory.Controls, "Vibration"));
            asset.Add(new SettingDefinition(StandardIds.ControlsVibrationIntensity, SettingValueType.Float, SettingValue.Float(0.8f), SettingCategory.Controls, "Vibration Intensity")
                .WithFloatRange(0f, 1f));

            // Accessibility
            asset.Add(new SettingDefinition(StandardIds.AccessibilityColorblind, SettingValueType.Option, SettingValue.Option(0), SettingCategory.Accessibility, "Colorblind Mode")
                .WithOptions("Off", "Protanopia", "Deuteranopia", "Tritanopia"));
            asset.Add(new SettingDefinition(StandardIds.AccessibilitySubtitleSize, SettingValueType.Option, SettingValue.Option(1), SettingCategory.Accessibility, "Subtitle Size")
                .WithOptions("Small", "Medium", "Large", "Extra Large"));
            asset.Add(new SettingDefinition(StandardIds.AccessibilityScreenShake, SettingValueType.Option, SettingValue.Option(2), SettingCategory.Accessibility, "Screen Shake")
                .WithOptions("Off", "Reduced", "Full"));
            asset.Add(new SettingDefinition(StandardIds.AccessibilityHighContrast, SettingValueType.Bool, SettingValue.Bool(false), SettingCategory.Accessibility, "High Contrast UI"));
            asset.Add(new SettingDefinition(StandardIds.AccessibilityTts, SettingValueType.Bool, SettingValue.Bool(false), SettingCategory.Accessibility, "Text to Speech"));

            EditorUtility.SetDirty(asset);
        }
    }
}
