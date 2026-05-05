using System;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// The set of value types that the settings system natively supports.
    /// Every setting reduces to one of these primitives at the storage layer.
    /// </summary>
    /// <remarks>
    /// Numeric values are stable (saved into Settings asset YAML). Do not renumber
    /// existing entries; only append new ones. Index 99 is reserved for <see cref="None"/>
    /// so the default-zero discriminant for a struct stays a meaningful primitive type
    /// (<see cref="Bool"/>) and existing serialized assets do not migrate.
    /// </remarks>
    public enum SettingValueType
    {
        /// <summary>Boolean toggle (e.g. VSync, mute).</summary>
        Bool = 0,
        /// <summary>32-bit signed integer (e.g. FPS cap, quality level index).</summary>
        Int = 1,
        /// <summary>Single-precision float (e.g. volume slider, sensitivity, FOV).</summary>
        Float = 2,
        /// <summary>String (e.g. player name).</summary>
        String = 3,
        /// <summary>Selection from a list of options, stored as an integer index.</summary>
        Option = 4,
        /// <summary>Sentinel meaning "no value." Used by the runtime to signal an unregistered id.</summary>
        None = 99,
    }

    /// <summary>
    /// A discriminated-union container holding any supported setting value.
    /// Use <see cref="SettingValue.Bool(bool)"/> and friends to construct.
    /// </summary>
    [Serializable]
    public struct SettingValue : IEquatable<SettingValue>
    {
        [SerializeField] private SettingValueType type;
        [SerializeField] private bool boolValue;
        [SerializeField] private int intValue;
        [SerializeField] private float floatValue;
        [SerializeField] private string stringValue;

        /// <summary>The value type currently held.</summary>
        public SettingValueType Type => type;

        /// <summary>True if this value carries no meaningful data (sentinel for unregistered ids).</summary>
        public bool IsNone => type == SettingValueType.None;

        /// <summary>Sentinel value representing "no value." Use to signal an unregistered id.</summary>
        public static SettingValue None => new SettingValue { type = SettingValueType.None };

        /// <summary>Construct a boolean setting value.</summary>
        public static SettingValue Bool(bool v) => new SettingValue { type = SettingValueType.Bool, boolValue = v };

        /// <summary>Construct an integer setting value.</summary>
        public static SettingValue Int(int v) => new SettingValue { type = SettingValueType.Int, intValue = v };

        /// <summary>Construct a float setting value.</summary>
        public static SettingValue Float(float v) => new SettingValue { type = SettingValueType.Float, floatValue = v };

        /// <summary>Construct a string setting value.</summary>
        public static SettingValue String(string v) => new SettingValue { type = SettingValueType.String, stringValue = v ?? string.Empty };

        /// <summary>Construct an option-index setting value.</summary>
        public static SettingValue Option(int index) => new SettingValue { type = SettingValueType.Option, intValue = index };

        /// <summary>Read the value as a boolean. Throws if the underlying type does not match.</summary>
        public bool AsBool()
        {
            if (type != SettingValueType.Bool) throw new InvalidOperationException($"SettingValue is {type}, not Bool.");
            return boolValue;
        }

        /// <summary>Read the value as an integer. Accepts Int and Option.</summary>
        public int AsInt()
        {
            if (type != SettingValueType.Int && type != SettingValueType.Option)
                throw new InvalidOperationException($"SettingValue is {type}, not Int or Option.");
            return intValue;
        }

        /// <summary>Read the value as a float.</summary>
        public float AsFloat()
        {
            if (type != SettingValueType.Float) throw new InvalidOperationException($"SettingValue is {type}, not Float.");
            return floatValue;
        }

        /// <summary>Read the value as a string.</summary>
        public string AsString()
        {
            if (type != SettingValueType.String) throw new InvalidOperationException($"SettingValue is {type}, not String.");
            return stringValue ?? string.Empty;
        }

        /// <summary>Read the value as an option index.</summary>
        public int AsOption()
        {
            if (type != SettingValueType.Option) throw new InvalidOperationException($"SettingValue is {type}, not Option.");
            return intValue;
        }

        /// <summary>
        /// Epsilon used when comparing two <see cref="SettingValueType.Float"/> values for
        /// change detection. Smaller deltas are treated as "no change," which prevents
        /// UI thrash when a slider drag emits many near-identical values per frame.
        /// </summary>
        public const float FloatEqualityEpsilon = 1e-5f;

        /// <inheritdoc/>
        public bool Equals(SettingValue other)
        {
            if (type != other.type) return false;
            switch (type)
            {
                case SettingValueType.Bool: return boolValue == other.boolValue;
                case SettingValueType.Int: return intValue == other.intValue;
                case SettingValueType.Float:
                    // NaN never equals anything, even itself; treat NaN==NaN as "no change"
                    // so a NaN-write doesn't infinitely re-fire change events.
                    if (float.IsNaN(floatValue) && float.IsNaN(other.floatValue)) return true;
                    return Mathf.Abs(floatValue - other.floatValue) < FloatEqualityEpsilon;
                case SettingValueType.String: return string.Equals(stringValue ?? string.Empty, other.stringValue ?? string.Empty, StringComparison.Ordinal);
                case SettingValueType.Option: return intValue == other.intValue;
                case SettingValueType.None: return true;
                default: return false;
            }
        }

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is SettingValue v && Equals(v);

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            switch (type)
            {
                case SettingValueType.Bool: return boolValue.GetHashCode();
                case SettingValueType.Int: return intValue.GetHashCode();
                case SettingValueType.Float: return floatValue.GetHashCode();
                case SettingValueType.String: return (stringValue ?? string.Empty).GetHashCode();
                case SettingValueType.Option: return intValue.GetHashCode();
                case SettingValueType.None: return 0;
                default: return 0;
            }
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            switch (type)
            {
                case SettingValueType.Bool: return boolValue ? "true" : "false";
                case SettingValueType.Int: return intValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
                case SettingValueType.Float: return floatValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
                case SettingValueType.String: return stringValue ?? string.Empty;
                case SettingValueType.Option: return intValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
                case SettingValueType.None: return "<none>";
                default: return string.Empty;
            }
        }
    }
}
