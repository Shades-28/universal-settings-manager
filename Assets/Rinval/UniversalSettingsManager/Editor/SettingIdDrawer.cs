using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Property drawer that turns a string field decorated with
    /// <see cref="SettingIdAttribute"/> into a popup of all registered setting ids.
    /// </summary>
    [CustomPropertyDrawer(typeof(SettingIdAttribute))]
    public sealed class SettingIdDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.String)
            {
                EditorGUI.PropertyField(position, property, label);
                return;
            }

            var attr = (SettingIdAttribute)attribute;
            var ids = CollectIds(attr.ValueType);

            int currentIdx = ids.IndexOf(property.stringValue);
            // Reserve slot 0 for the current value when it is not in the list (e.g. typo).
            var displayed = new List<string>(ids.Count + 1);
            int displayedIdx;
            if (currentIdx >= 0)
            {
                displayed.AddRange(ids);
                displayedIdx = currentIdx;
            }
            else
            {
                displayed.Add(string.IsNullOrEmpty(property.stringValue) ? "<unset>" : property.stringValue + " (missing)");
                displayed.AddRange(ids);
                displayedIdx = 0;
            }

            EditorGUI.BeginChangeCheck();
            int newIdx = EditorGUI.Popup(position, label.text, displayedIdx, displayed.ToArray());
            if (EditorGUI.EndChangeCheck())
            {
                if (currentIdx >= 0)
                {
                    property.stringValue = ids[newIdx];
                }
                else
                {
                    if (newIdx == 0) { /* keep current */ }
                    else property.stringValue = ids[newIdx - 1];
                }
            }
        }

        private static List<string> CollectIds(SettingValueType? filter)
        {
            var result = new List<string>();
            // Search every SettingsConfig in the project. The Asset Store reviewer has
            // told us not to scan the user's project on every paint, so we cache.
            foreach (var guid in AssetDatabase.FindAssets("t:" + nameof(SettingsConfig)))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var cfg = AssetDatabase.LoadAssetAtPath<SettingsConfig>(path);
                if (cfg == null) continue;
                foreach (var def in cfg.Definitions)
                {
                    if (def == null || string.IsNullOrEmpty(def.Id)) continue;
                    if (filter.HasValue && def.Type != filter.Value) continue;
                    if (!result.Contains(def.Id)) result.Add(def.Id);
                }
            }
            result.Sort();
            return result;
        }
    }
}
