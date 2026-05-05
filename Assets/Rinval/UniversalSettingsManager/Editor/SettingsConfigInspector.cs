using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Custom inspector for <see cref="SettingsConfig"/>. Adds duplicate-id validation,
    /// a "seed standard definitions" button, and a quick "save / load test" pair.
    /// </summary>
    [CustomEditor(typeof(SettingsConfig))]
    public sealed class SettingsConfigInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var cfg = (SettingsConfig)target;

            EditorGUILayout.Space();
            ValidateDuplicateIds(cfg);
            ValidateMissingFields(cfg);

            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Seed Standard Definitions"))
                {
                    if (EditorUtility.DisplayDialog("Seed Standard Definitions",
                            "This appends the standard set of graphics, audio, controls, and accessibility " +
                            "definitions if they are not already present. Existing definitions are not modified.\n\n" +
                            "Continue?", "Seed", "Cancel"))
                    {
                        SettingsConfigBootstrapper.SeedStandardDefinitions(cfg);
                        serializedObject.Update();
                    }
                }
                if (GUILayout.Button("Clear Saved Settings"))
                {
                    if (EditorUtility.DisplayDialog("Clear Saved Settings",
                            $"Delete saved player settings under key '{cfg.SaveKey}'?", "Delete", "Cancel"))
                    {
                        new PlayerPrefsSettingsSaver().Delete(cfg.SaveKey);
                    }
                }
            }
        }

        private void ValidateDuplicateIds(SettingsConfig cfg)
        {
            var seen = new HashSet<string>();
            var dupes = new List<string>();
            foreach (var def in cfg.Definitions)
            {
                if (def == null || string.IsNullOrEmpty(def.Id)) continue;
                if (!seen.Add(def.Id)) dupes.Add(def.Id);
            }
            if (dupes.Count > 0)
            {
                EditorGUILayout.HelpBox(
                    "Duplicate setting ids detected:\n - " + string.Join("\n - ", dupes) +
                    "\n\nIds must be unique. Edit the duplicates above.",
                    MessageType.Error);
            }
        }

        private void ValidateMissingFields(SettingsConfig cfg)
        {
            int missingId = 0;
            foreach (var def in cfg.Definitions)
            {
                if (def == null) continue;
                if (string.IsNullOrEmpty(def.Id)) missingId++;
            }
            if (missingId > 0)
            {
                EditorGUILayout.HelpBox(
                    $"{missingId} definition(s) are missing an id. Set the Id field on each definition.",
                    MessageType.Warning);
            }
        }
    }
}
