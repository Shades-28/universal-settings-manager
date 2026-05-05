using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.USM
{
    /// <summary>
    /// One-shot builder that constructs the default SettingsMenu and
    /// QuickSettingsPanel prefabs from code, writes them under the package's
    /// Prefabs folder, and creates a default <see cref="SettingsTheme"/> asset.
    /// </summary>
    /// <remarks>
    /// This is run once at package authoring time (not by buyers). The output
    /// prefabs are committed into the package and shipped to the Asset Store.
    /// Buyers can re-run it via the menu if they want to regenerate from scratch.
    /// </remarks>
    internal static class SettingsMenuPrefabBuilder
    {
        private const string PrefabFolder = "Assets/Rinval/UniversalSettingsManager/Prefabs";
        private const string ThemePath = PrefabFolder + "/DefaultSettingsTheme.asset";
        private const string SettingsMenuPath = PrefabFolder + "/SettingsMenu.prefab";
        private const string QuickPanelPath = PrefabFolder + "/QuickSettingsPanel.prefab";

        [MenuItem("Rinval/USM/Build Default Prefabs", priority = 10)]
        public static void Build()
        {
            EnsureFolder(PrefabFolder);
            var theme = LoadOrCreateTheme();
            BuildSettingsMenu(theme);
            BuildQuickSettingsPanel(theme);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("USM",
                "Default prefabs built:\n" +
                $" - {SettingsMenuPath}\n" +
                $" - {QuickPanelPath}\n" +
                $" - {ThemePath}",
                "OK");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            System.IO.Directory.CreateDirectory(path);
            AssetDatabase.Refresh();
        }

        private static SettingsTheme LoadOrCreateTheme()
        {
            var existing = AssetDatabase.LoadAssetAtPath<SettingsTheme>(ThemePath);
            if (existing != null) return existing;
            var theme = ScriptableObject.CreateInstance<SettingsTheme>();
            AssetDatabase.CreateAsset(theme, ThemePath);
            return theme;
        }

        // ---------- SettingsMenu prefab ----------

        private static void BuildSettingsMenu(SettingsTheme theme)
        {
            var root = new GameObject("SettingsMenu", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var panel = AddPanel(root.transform, "Panel", new Vector2(900, 700), theme.background);
            var view = panel.AddComponent<SettingsView>();

            // Title
            var title = AddText(panel.transform, "Title", "Settings", 36, theme.foreground, theme.headingFont != null ? theme.headingFont : null);
            var titleRT = title.rectTransform;
            titleRT.anchorMin = new Vector2(0, 1); titleRT.anchorMax = new Vector2(1, 1);
            titleRT.pivot = new Vector2(0.5f, 1f);
            titleRT.anchoredPosition = new Vector2(0, -20);
            titleRT.sizeDelta = new Vector2(0, 50);

            // Tab bar
            var tabBar = AddRect(panel.transform, "TabBar", new Vector2(0, -90), new Vector2(0, 40));
            var tabBarRT = tabBar.GetComponent<RectTransform>();
            tabBarRT.anchorMin = new Vector2(0, 1); tabBarRT.anchorMax = new Vector2(1, 1);
            tabBarRT.pivot = new Vector2(0.5f, 1f);
            tabBarRT.sizeDelta = new Vector2(-40, 40);
            var hl = tabBar.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = 8; hl.childAlignment = TextAnchor.MiddleCenter; hl.childForceExpandWidth = true; hl.childControlWidth = true;

            // Content area (one container per tab)
            var content = AddRect(panel.transform, "Content", new Vector2(0, -150), Vector2.zero);
            var contentRT = content.GetComponent<RectTransform>();
            contentRT.anchorMin = new Vector2(0, 0); contentRT.anchorMax = new Vector2(1, 1);
            contentRT.offsetMin = new Vector2(20, 80);
            contentRT.offsetMax = new Vector2(-20, -150);

            var tabs = new List<SettingsView.Tab>();
            tabs.Add(BuildTab(view, tabBar.transform, content.transform, "Graphics", SettingCategory.Graphics, theme));
            tabs.Add(BuildTab(view, tabBar.transform, content.transform, "Audio", SettingCategory.Audio, theme));
            tabs.Add(BuildTab(view, tabBar.transform, content.transform, "Controls", SettingCategory.Controls, theme));
            tabs.Add(BuildTab(view, tabBar.transform, content.transform, "Accessibility", SettingCategory.Accessibility, theme));

            // Bottom bar with Apply / Revert / Reset / Close
            var bottom = AddRect(panel.transform, "BottomBar", new Vector2(0, 30), Vector2.zero);
            var bottomRT = bottom.GetComponent<RectTransform>();
            bottomRT.anchorMin = new Vector2(0, 0); bottomRT.anchorMax = new Vector2(1, 0);
            bottomRT.pivot = new Vector2(0.5f, 0f);
            bottomRT.anchoredPosition = new Vector2(0, 16);
            bottomRT.sizeDelta = new Vector2(-40, 50);
            var bhl = bottom.AddComponent<HorizontalLayoutGroup>();
            bhl.spacing = 8; bhl.childAlignment = TextAnchor.MiddleCenter; bhl.childForceExpandWidth = true; bhl.childControlWidth = true;

            var resetCat = AddButton(bottom.transform, "Reset Tab", theme);
            var resetAll = AddButton(bottom.transform, "Reset All", theme);
            var revert = AddButton(bottom.transform, "Revert", theme);
            var apply = AddPrimaryButton(bottom.transform, "Apply", theme);
            var close = AddButton(bottom.transform, "Close", theme);

            // Auto-revert banner
            var banner = AddRect(panel.transform, "AutoRevertBanner", new Vector2(0, 90), Vector2.zero);
            var bannerRT = banner.GetComponent<RectTransform>();
            bannerRT.anchorMin = new Vector2(0, 0); bannerRT.anchorMax = new Vector2(1, 0);
            bannerRT.pivot = new Vector2(0.5f, 0f);
            bannerRT.anchoredPosition = new Vector2(0, 80);
            bannerRT.sizeDelta = new Vector2(-40, 60);
            var bannerImg = banner.AddComponent<Image>();
            bannerImg.color = theme.warning * 0.4f + theme.background * 0.6f;
            var bannerHL = banner.AddComponent<HorizontalLayoutGroup>();
            bannerHL.spacing = 8; bannerHL.childAlignment = TextAnchor.MiddleCenter;
            var bannerText = AddText(banner.transform, "Text", "Keep these display settings? Reverting in 15s", 18, theme.foreground, theme.bodyFont);
            bannerText.alignment = TextAlignmentOptions.MidlineLeft;
            var keep = AddPrimaryButton(banner.transform, "Keep", theme);
            var revertNow = AddButton(banner.transform, "Revert", theme);
            banner.SetActive(false);

            // Wire SettingsView fields via SerializedObject for clean prefab serialization.
            var so = new SerializedObject(view);
            SetTabsArray(so, tabs);
            so.FindProperty("activeTabColor").colorValue = theme.accent;
            so.FindProperty("inactiveTabColor").colorValue = theme.muted;
            so.FindProperty("applyButton").objectReferenceValue = apply;
            so.FindProperty("revertButton").objectReferenceValue = revert;
            so.FindProperty("resetCategoryButton").objectReferenceValue = resetCat;
            so.FindProperty("resetAllButton").objectReferenceValue = resetAll;
            so.FindProperty("closeButton").objectReferenceValue = close;
            so.FindProperty("autoRevertBanner").objectReferenceValue = banner;
            so.FindProperty("autoRevertText").objectReferenceValue = bannerText;
            so.FindProperty("keepChangesButton").objectReferenceValue = keep;
            so.FindProperty("revertNowButton").objectReferenceValue = revertNow;
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, SettingsMenuPath);
            Object.DestroyImmediate(root);
        }

        private static void SetTabsArray(SerializedObject so, List<SettingsView.Tab> tabs)
        {
            var arr = so.FindProperty("tabs");
            arr.arraySize = tabs.Count;
            for (int i = 0; i < tabs.Count; i++)
            {
                var el = arr.GetArrayElementAtIndex(i);
                el.FindPropertyRelative("category").enumValueIndex = (int)tabs[i].category;
                el.FindPropertyRelative("button").objectReferenceValue = tabs[i].button;
                el.FindPropertyRelative("content").objectReferenceValue = tabs[i].content;
                el.FindPropertyRelative("label").objectReferenceValue = tabs[i].label;
            }
        }

        private static SettingsView.Tab BuildTab(SettingsView view, Transform tabBar, Transform contentParent,
            string title, SettingCategory category, SettingsTheme theme)
        {
            var btn = AddButton(tabBar, title, theme);
            var content = AddRect(contentParent, "Content_" + title, Vector2.zero, Vector2.zero);
            var rt = content.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var vl = content.AddComponent<VerticalLayoutGroup>();
            vl.spacing = theme.rowSpacing; vl.padding = new RectOffset(theme.panelPadding, theme.panelPadding, theme.panelPadding, theme.panelPadding);
            vl.childForceExpandHeight = false; vl.childControlHeight = true; vl.childControlWidth = true; vl.childForceExpandWidth = true;

            // Each tab gets a placeholder explaining how to add widgets.
            var hint = AddText(content.transform, "Hint",
                $"Add SettingsToggleWidget / SettingsSliderWidget / SettingsDropdownWidget rows here. " +
                $"Pick a setting id from the Graphics / Audio / Controls / Accessibility category.",
                14, theme.muted, theme.bodyFont);
            hint.alignment = TextAlignmentOptions.TopLeft;
            var hintRT = hint.rectTransform;
            hintRT.sizeDelta = new Vector2(0, 60);

            var label = btn.GetComponentInChildren<TMP_Text>();
            return new SettingsView.Tab
            {
                category = category,
                button = btn,
                content = content,
                label = label,
            };
        }

        // ---------- QuickSettingsPanel prefab ----------

        private static void BuildQuickSettingsPanel(SettingsTheme theme)
        {
            var root = new GameObject("QuickSettingsPanel", typeof(RectTransform));
            var rt = root.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(420, 320);

            var bg = root.AddComponent<Image>();
            bg.color = theme.background;

            var vl = root.AddComponent<VerticalLayoutGroup>();
            vl.spacing = theme.rowSpacing; vl.padding = new RectOffset(theme.panelPadding, theme.panelPadding, theme.panelPadding, theme.panelPadding);
            vl.childForceExpandHeight = false; vl.childControlHeight = true; vl.childControlWidth = true; vl.childForceExpandWidth = true;

            var title = AddText(root.transform, "Title", "Quick Settings", 24, theme.foreground, theme.headingFont);
            title.alignment = TextAlignmentOptions.Top;

            var hint = AddText(root.transform, "Hint",
                "Add SettingsToggleWidget / SettingsSliderWidget rows here, pre-bound to e.g. audio.master and controls.mouseSensX. " +
                "Both this panel and the full SettingsMenu read from the same source of truth.",
                12, theme.muted, theme.bodyFont);
            hint.alignment = TextAlignmentOptions.TopLeft;

            root.AddComponent<QuickSettingsPanel>();

            PrefabUtility.SaveAsPrefabAsset(root, QuickPanelPath);
            Object.DestroyImmediate(root);
        }

        // ---------- low-level UI helpers ----------

        private static GameObject AddPanel(Transform parent, string name, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static GameObject AddRect(Transform parent, string name, Vector2 anchored, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = anchored;
            rt.sizeDelta = size;
            return go;
        }

        private static TMP_Text AddText(Transform parent, string name, string text, int fontSize, Color color, TMP_FontAsset font)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            if (font != null) tmp.font = font;
            tmp.alignment = TextAlignmentOptions.Center;
            return tmp;
        }

        private static Button AddButton(Transform parent, string label, SettingsTheme theme)
        {
            var go = new GameObject("Button_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(120, 36);
            var img = go.GetComponent<Image>();
            img.color = theme.muted * 0.4f + theme.background * 0.6f;
            var labelGo = AddText(go.transform, "Label", label, 16, theme.foreground, theme.bodyFont);
            var lrt = labelGo.rectTransform;
            lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero; lrt.offsetMax = Vector2.zero;
            return go.GetComponent<Button>();
        }

        private static Button AddPrimaryButton(Transform parent, string label, SettingsTheme theme)
        {
            var b = AddButton(parent, label, theme);
            b.GetComponent<Image>().color = theme.accent;
            return b;
        }
    }
}
