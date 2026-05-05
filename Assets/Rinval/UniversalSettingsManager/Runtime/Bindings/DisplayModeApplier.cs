using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Applies a resolution + refresh rate + window mode set as a unit, with the
    /// 15-second auto-revert behaviour for un-confirmed changes.
    /// </summary>
    /// <remarks>
    /// The settings UI calls <see cref="RequestApply"/> after a player picks a new
    /// display mode; the applier stores the previous mode, applies the new one,
    /// and starts a countdown. If the player calls <see cref="Confirm"/> before
    /// the timeout, the change persists. Otherwise <see cref="Revert"/> is called
    /// automatically.
    /// </remarks>
    public sealed class DisplayModeApplier : MonoBehaviour
    {
        private static DisplayModeApplier instance;

        /// <summary>Singleton accessor; the instance lives on a hidden DontDestroyOnLoad object.</summary>
        public static DisplayModeApplier Instance
        {
            get
            {
                if (instance != null) return instance;
                var go = new GameObject("[USM] DisplayModeApplier");
                DontDestroyOnLoad(go);
                go.hideFlags = HideFlags.HideAndDontSave;
                instance = go.AddComponent<DisplayModeApplier>();
                return instance;
            }
        }

        private bool pending;
        private float deadline;
        private int prevWidth, prevHeight;
        private FullScreenMode prevMode;
        private RefreshRate prevRefresh;

        /// <summary>True if a display change is pending confirmation.</summary>
        public bool IsPending => pending;

        /// <summary>Seconds remaining in the auto-revert countdown, or zero if no change is pending.</summary>
        public float SecondsRemaining => pending ? Mathf.Max(0f, deadline - Time.unscaledTime) : 0f;

        /// <summary>
        /// Apply a new display mode and arm the auto-revert countdown. The previous
        /// mode is captured so <see cref="Revert"/> can restore it.
        /// </summary>
        public void RequestApply(int width, int height, FullScreenMode mode, int refreshHz, float autoRevertSeconds)
        {
            // Capture state to revert to.
            prevWidth = Screen.width;
            prevHeight = Screen.height;
            prevMode = Screen.fullScreenMode;
#if UNITY_2022_2_OR_NEWER
            prevRefresh = Screen.currentResolution.refreshRateRatio;
            var newRefresh = new RefreshRate { numerator = (uint)Mathf.Max(1, refreshHz), denominator = 1 };
            Screen.SetResolution(width, height, mode, newRefresh);
#else
            Screen.SetResolution(width, height, mode, Mathf.Max(0, refreshHz));
#endif
            pending = true;
            deadline = Time.unscaledTime + Mathf.Max(1f, autoRevertSeconds);
        }

        /// <summary>Confirm the pending display change; the countdown clears.</summary>
        public void Confirm()
        {
            pending = false;
        }

        /// <summary>Revert to the previously-captured display mode.</summary>
        public void Revert()
        {
            if (!pending) return;
            pending = false;
#if UNITY_2022_2_OR_NEWER
            Screen.SetResolution(prevWidth, prevHeight, prevMode, prevRefresh);
#else
            Screen.SetResolution(prevWidth, prevHeight, prevMode);
#endif
        }

        private void Update()
        {
            if (!pending) return;
            if (Time.unscaledTime < deadline) return;
            Revert();
        }
    }
}
