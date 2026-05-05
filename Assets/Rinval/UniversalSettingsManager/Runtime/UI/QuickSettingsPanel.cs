using System.Collections.Generic;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// A minimal pause-menu panel that surfaces a hand-picked subset of settings
    /// and shares the same source of truth as the full <see cref="SettingsView"/>.
    /// </summary>
    /// <remarks>
    /// The buyer authors a list of widgets in the prefab (each with its own setting id),
    /// or programmatically passes an id list at runtime via <see cref="ConfigureIds"/>.
    /// The panel itself is "dumb": it has no apply/revert flow, since pause-menu
    /// changes are expected to apply live.
    /// </remarks>
    [AddComponentMenu("Rinval/USM/UI/Quick Settings Panel")]
    public sealed class QuickSettingsPanel : MonoBehaviour
    {
        [Tooltip("Widgets that participate in this quick panel. Order = display order.")]
        [SerializeField] private List<SettingsWidget> widgets = new List<SettingsWidget>();

        /// <summary>Reassign the panel's widgets to bind to a new set of setting ids.</summary>
        public void ConfigureIds(IReadOnlyList<string> ids)
        {
            int count = Mathf.Min(widgets.Count, ids.Count);
            for (int i = 0; i < count; i++)
            {
                if (widgets[i] != null) widgets[i].SettingId = ids[i];
            }
            for (int i = count; i < widgets.Count; i++)
            {
                if (widgets[i] != null) widgets[i].gameObject.SetActive(false);
            }
        }

        /// <summary>Show or hide the panel.</summary>
        public void SetVisible(bool visible) => gameObject.SetActive(visible);
    }
}
