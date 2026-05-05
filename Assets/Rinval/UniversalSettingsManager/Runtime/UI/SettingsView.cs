using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.USM
{
    /// <summary>
    /// Top-level controller for the full settings menu prefab. Manages tab
    /// switching, the apply / revert / reset buttons, and the auto-revert
    /// confirmation banner for display-mode changes.
    /// </summary>
    [AddComponentMenu("Rinval/USM/UI/Settings View")]
    public sealed class SettingsView : MonoBehaviour
    {
        /// <summary>One tab in the menu, with a button and a content panel.</summary>
        [System.Serializable]
        public class Tab
        {
            /// <summary>The category this tab represents. Affects per-category reset.</summary>
            public SettingCategory category = SettingCategory.Graphics;
            /// <summary>The tab's button (in the tab bar).</summary>
            public Button button;
            /// <summary>The content panel shown when this tab is active.</summary>
            public GameObject content;
            /// <summary>Optional label on the tab button (highlights the active tab).</summary>
            public TMP_Text label;
        }

        [Header("Tabs")]
        [SerializeField] private List<Tab> tabs = new List<Tab>();
        [SerializeField] private Color activeTabColor = Color.white;
        [SerializeField] private Color inactiveTabColor = new Color(1, 1, 1, 0.5f);

        [Header("Buttons")]
        [SerializeField] private Button applyButton;
        [SerializeField] private Button revertButton;
        [SerializeField] private Button resetCategoryButton;
        [SerializeField] private Button resetAllButton;
        [SerializeField] private Button closeButton;

        [Header("Auto-revert banner")]
        [Tooltip("Banner shown while a display-mode change awaits confirmation.")]
        [SerializeField] private GameObject autoRevertBanner;
        [SerializeField] private TMP_Text autoRevertText;
        [SerializeField] private Button keepChangesButton;
        [SerializeField] private Button revertNowButton;
        [SerializeField] private string autoRevertFormat = "Keep these display settings? Reverting in {0:0}s";

        /// <summary>Fires when the close button is clicked.</summary>
        public event System.Action Closed;

        private int activeTabIndex = -1;

        private void OnEnable()
        {
            for (int i = 0; i < tabs.Count; i++)
            {
                int captured = i;
                if (tabs[i].button != null)
                    tabs[i].button.onClick.AddListener(() => SetActiveTab(captured));
            }

            if (applyButton != null) applyButton.onClick.AddListener(OnApply);
            if (revertButton != null) revertButton.onClick.AddListener(OnRevert);
            if (resetCategoryButton != null) resetCategoryButton.onClick.AddListener(OnResetCategory);
            if (resetAllButton != null) resetAllButton.onClick.AddListener(OnResetAll);
            if (closeButton != null) closeButton.onClick.AddListener(OnClose);
            if (keepChangesButton != null) keepChangesButton.onClick.AddListener(OnKeepDisplayChange);
            if (revertNowButton != null) revertNowButton.onClick.AddListener(OnRevertDisplayChange);

            if (tabs.Count > 0) SetActiveTab(0);
            UpdateAutoRevertBanner();
        }

        private void OnDisable()
        {
            for (int i = 0; i < tabs.Count; i++)
            {
                if (tabs[i].button != null) tabs[i].button.onClick.RemoveAllListeners();
            }
            if (applyButton != null) applyButton.onClick.RemoveListener(OnApply);
            if (revertButton != null) revertButton.onClick.RemoveListener(OnRevert);
            if (resetCategoryButton != null) resetCategoryButton.onClick.RemoveListener(OnResetCategory);
            if (resetAllButton != null) resetAllButton.onClick.RemoveListener(OnResetAll);
            if (closeButton != null) closeButton.onClick.RemoveListener(OnClose);
            if (keepChangesButton != null) keepChangesButton.onClick.RemoveListener(OnKeepDisplayChange);
            if (revertNowButton != null) revertNowButton.onClick.RemoveListener(OnRevertDisplayChange);
        }

        private void Update()
        {
            UpdateAutoRevertBanner();
        }

        /// <summary>
        /// Programmatically switch the active tab. The index is clamped to the
        /// valid range; out-of-range values resolve to the first or last tab.
        /// </summary>
        public void SetActiveTab(int idx)
        {
            if (tabs.Count == 0) { activeTabIndex = -1; return; }
            idx = Mathf.Clamp(idx, 0, tabs.Count - 1);
            activeTabIndex = idx;
            for (int i = 0; i < tabs.Count; i++)
            {
                bool active = i == idx;
                if (tabs[i].content != null) tabs[i].content.SetActive(active);
                if (tabs[i].label != null) tabs[i].label.color = active ? activeTabColor : inactiveTabColor;
            }
        }

        private void OnApply()
        {
            Settings.Confirm();
            Settings.Save();
        }

        private void OnRevert()
        {
            Settings.Revert();
        }

        private void OnResetCategory()
        {
            if (activeTabIndex < 0 || activeTabIndex >= tabs.Count) return;
            Settings.ResetCategory(tabs[activeTabIndex].category);
        }

        private void OnResetAll()
        {
            Settings.ResetAll();
        }

        private void OnClose()
        {
            // The player is leaving the menu without explicitly clicking Apply.
            // Treat this as "abandon unconfirmed changes" rather than auto-confirming,
            // matching the user expectation set by Apply being a separate button.
            if (Settings.HasPendingChanges) Settings.Revert();
            // Also revert any pending display-mode change (it auto-reverts anyway, but
            // the player closing the menu should not have to wait out the countdown).
            if (DisplayModeApplier.Instance.IsPending) DisplayModeApplier.Instance.Revert();
            Closed?.Invoke();
            gameObject.SetActive(false);
        }

        private void OnKeepDisplayChange()
        {
            DisplayModeApplier.Instance.Confirm();
            UpdateAutoRevertBanner();
        }

        private void OnRevertDisplayChange()
        {
            DisplayModeApplier.Instance.Revert();
            UpdateAutoRevertBanner();
        }

        private void UpdateAutoRevertBanner()
        {
            if (autoRevertBanner == null) return;
            bool pending = DisplayModeApplier.Instance.IsPending;
            if (autoRevertBanner.activeSelf != pending) autoRevertBanner.SetActive(pending);
            if (pending && autoRevertText != null)
            {
                autoRevertText.text = string.Format(autoRevertFormat, DisplayModeApplier.Instance.SecondsRemaining);
            }
        }
    }
}
