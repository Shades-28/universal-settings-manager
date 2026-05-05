using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Categories used to group settings in the UI and for per-category reset operations.
    /// </summary>
    public enum SettingCategory
    {
        /// <summary>Graphics settings (resolution, quality, post-processing toggles).</summary>
        Graphics = 0,
        /// <summary>Audio settings (volume sliders, mute toggles).</summary>
        Audio = 1,
        /// <summary>Input and controller settings (sensitivity, vibration).</summary>
        Controls = 2,
        /// <summary>Accessibility settings (colorblind modes, subtitle size, screen shake).</summary>
        Accessibility = 3,
        /// <summary>Custom user-defined category.</summary>
        Custom = 99,
    }

    /// <summary>
    /// Declarative, designer-authored definition of a single setting.
    /// Defines the value type, default, allowed range, and metadata used by the UI.
    /// </summary>
    [Serializable]
    public class SettingDefinition
    {
        [SerializeField] private string id;
        [SerializeField] private SettingValueType type;
        [SerializeField] private SettingCategory category = SettingCategory.Custom;
        [SerializeField] private string displayName;
        [SerializeField] private string description;

        [SerializeField] private SettingValue defaultValue;

        [SerializeField] private float minFloat;
        [SerializeField] private float maxFloat = 1f;
        [SerializeField] private int minInt;
        [SerializeField] private int maxInt = 100;

        [SerializeField] private List<string> optionLabels = new List<string>();

        [SerializeField] private bool applyImmediately = true;

        /// <summary>The unique stable identifier for this setting (e.g. "audio.master").</summary>
        public string Id => id;

        /// <summary>The primitive type stored at the persistence layer.</summary>
        public SettingValueType Type => type;

        /// <summary>The UI category this setting belongs to.</summary>
        public SettingCategory Category => category;

        /// <summary>Human-readable display name for the setting (used in UI labels).</summary>
        public string DisplayName => string.IsNullOrEmpty(displayName) ? id : displayName;

        /// <summary>Optional longer description (used in tooltips).</summary>
        public string Description => description ?? string.Empty;

        /// <summary>The default value used on first launch and on reset.</summary>
        public SettingValue DefaultValue => defaultValue;

        /// <summary>Minimum allowed float value (for Float-typed settings).</summary>
        public float MinFloat => minFloat;

        /// <summary>Maximum allowed float value (for Float-typed settings).</summary>
        public float MaxFloat => maxFloat;

        /// <summary>Minimum allowed integer value (for Int-typed settings).</summary>
        public int MinInt => minInt;

        /// <summary>Maximum allowed integer value (for Int-typed settings).</summary>
        public int MaxInt => maxInt;

        /// <summary>Labels for an Option-typed setting; the stored value is the index into this list.</summary>
        public IReadOnlyList<string> OptionLabels => optionLabels;

        /// <summary>
        /// If true, value changes propagate to bindings the moment they are set.
        /// If false, changes are buffered until <see cref="Settings.Confirm"/> is called.
        /// </summary>
        public bool ApplyImmediately => applyImmediately;

        /// <summary>Default constructor used by the Inspector and serialization.</summary>
        public SettingDefinition() { }

        /// <summary>Construct a setting definition. Used internally and by tests.</summary>
        public SettingDefinition(string id, SettingValueType type, SettingValue defaultValue,
            SettingCategory category = SettingCategory.Custom, string displayName = null,
            string description = null, bool applyImmediately = true)
        {
            this.id = id;
            this.type = type;
            this.defaultValue = defaultValue;
            this.category = category;
            this.displayName = displayName;
            this.description = description;
            this.applyImmediately = applyImmediately;
        }

        /// <summary>Set the float clamp range. Returns this for fluent chaining.</summary>
        public SettingDefinition WithFloatRange(float min, float max)
        {
            minFloat = min;
            maxFloat = max;
            return this;
        }

        /// <summary>Set the int clamp range. Returns this for fluent chaining.</summary>
        public SettingDefinition WithIntRange(int min, int max)
        {
            minInt = min;
            maxInt = max;
            return this;
        }

        /// <summary>Set the option labels for an Option-typed setting. Returns this for fluent chaining.</summary>
        public SettingDefinition WithOptions(params string[] labels)
        {
            optionLabels = new List<string>(labels ?? Array.Empty<string>());
            return this;
        }

        /// <summary>
        /// Clamp a value against the constraints of this definition.
        /// No-op for types where clamping is not meaningful.
        /// </summary>
        public SettingValue Clamp(SettingValue value)
        {
            switch (type)
            {
                case SettingValueType.Float:
                    return SettingValue.Float(Mathf.Clamp(value.AsFloat(), minFloat, maxFloat));
                case SettingValueType.Int:
                    return SettingValue.Int(Mathf.Clamp(value.AsInt(), minInt, maxInt));
                case SettingValueType.Option:
                    if (optionLabels == null || optionLabels.Count == 0) return value;
                    return SettingValue.Option(Mathf.Clamp(value.AsOption(), 0, optionLabels.Count - 1));
                default:
                    return value;
            }
        }
    }
}
