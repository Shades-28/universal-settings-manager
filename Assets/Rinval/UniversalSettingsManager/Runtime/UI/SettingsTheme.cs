using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Visual theme asset. Drives colors, fonts, corner radii, and spacing for
    /// the settings UI. Swap themes at runtime to support high-contrast mode.
    /// </summary>
    [CreateAssetMenu(menuName = "Rinval/USM/Settings Theme", fileName = "SettingsTheme", order = 1)]
    public class SettingsTheme : ScriptableObject
    {
        /// <summary>Primary surface (panels, tabs).</summary>
        [Header("Colors")]
        public Color background = new Color(0.07f, 0.07f, 0.09f, 0.96f);
        /// <summary>Foreground color for body text.</summary>
        public Color foreground = new Color(0.9f, 0.9f, 0.92f);
        /// <summary>Accent color for the active tab, slider fill, toggle check.</summary>
        public Color accent = new Color(0.2f, 0.55f, 1f);
        /// <summary>Muted text and disabled controls.</summary>
        public Color muted = new Color(0.6f, 0.6f, 0.65f);
        /// <summary>Color used for the auto-revert banner.</summary>
        public Color warning = new Color(0.95f, 0.7f, 0.2f);

        /// <summary>Font asset used for body text. Optional; falls back to TMP default if null.</summary>
        [Header("Typography")]
        public TMPro.TMP_FontAsset bodyFont;
        /// <summary>Font asset used for headings. Optional.</summary>
        public TMPro.TMP_FontAsset headingFont;

        /// <summary>Common corner radius for panels and controls (in px, used by IMGUI-aware widgets).</summary>
        [Header("Geometry")]
        [Range(0, 32)] public int cornerRadius = 8;
        /// <summary>Vertical spacing between rows in a settings list.</summary>
        [Range(0, 32)] public int rowSpacing = 6;
        /// <summary>Padding inside panels.</summary>
        [Range(0, 64)] public int panelPadding = 16;
    }
}
