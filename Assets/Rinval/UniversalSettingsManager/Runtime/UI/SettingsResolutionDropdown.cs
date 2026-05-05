using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Specialized dropdown for resolution selection. Populates options from
    /// <see cref="Screen.resolutions"/> (deduplicated by width/height), and on
    /// selection writes width, height, and refresh-rate setting ids together
    /// via <see cref="DisplayModeApplier"/> with auto-revert.
    /// </summary>
    [AddComponentMenu("Rinval/USM/UI/Settings Resolution Dropdown")]
    [RequireComponent(typeof(TMP_Dropdown))]
    public sealed class SettingsResolutionDropdown : MonoBehaviour
    {
        [Tooltip("Hide entries below this aspect ratio. 0 = no filtering.")]
        [SerializeField] private float minAspect;

        [Tooltip("Hide entries with refresh rate below this Hz. 0 = no filtering.")]
        [SerializeField] private int minRefreshHz;

        private TMP_Dropdown dropdown;
        private List<Resolution> entries;

        private void OnEnable()
        {
            dropdown = GetComponent<TMP_Dropdown>();
            BuildOptions();
            dropdown.onValueChanged.AddListener(OnUserChange);
        }

        private void OnDisable()
        {
            if (dropdown != null) dropdown.onValueChanged.RemoveListener(OnUserChange);
        }

        private void BuildOptions()
        {
            var seen = new HashSet<long>();
            entries = new List<Resolution>(Screen.resolutions.Length);
            foreach (var r in Screen.resolutions)
            {
                if (minAspect > 0f && (float)r.width / Mathf.Max(1, r.height) < minAspect) continue;
                int hz = ResolutionRefreshHz(r);
                if (minRefreshHz > 0 && hz < minRefreshHz) continue;
                long key = ((long)r.width << 32) | (uint)r.height;
                if (seen.Contains(key)) continue;
                seen.Add(key);
                entries.Add(r);
            }
            var labels = new List<string>(entries.Count);
            foreach (var r in entries)
            {
                labels.Add($"{r.width} x {r.height}");
            }
            dropdown.ClearOptions();
            dropdown.AddOptions(labels);

            int currentIdx = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].width == Screen.width && entries[i].height == Screen.height) { currentIdx = i; break; }
            }
            dropdown.SetValueWithoutNotify(currentIdx);
        }

        private void OnUserChange(int idx)
        {
            if (idx < 0 || idx >= entries.Count) return;
            var r = entries[idx];
            int hz = ResolutionRefreshHz(r);

            // Stage the three values as transients and confirm them as a batch so
            // listeners that look at width/height/refresh together see one consistent
            // change rather than three intermediate states.
            Settings.SetTransient(StandardIds.GraphicsResolutionWidth, r.width);
            Settings.SetTransient(StandardIds.GraphicsResolutionHeight, r.height);
            Settings.SetTransient(StandardIds.GraphicsRefreshRate, hz);
            Settings.Confirm();

            float secs = Settings.Config != null ? Settings.Config.DisplayChangeAutoRevertSeconds : 15f;
            DisplayModeApplier.Instance.RequestApply(r.width, r.height, Screen.fullScreenMode, hz, secs);
        }

        private static int ResolutionRefreshHz(Resolution r)
        {
#if UNITY_2022_2_OR_NEWER
            return Mathf.RoundToInt((float)r.refreshRateRatio.value);
#else
            return r.refreshRate;
#endif
        }
    }
}
