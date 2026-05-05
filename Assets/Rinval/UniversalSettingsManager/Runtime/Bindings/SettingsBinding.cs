using UnityEngine;
using UnityEngine.Events;

namespace Rinval.USM
{
    /// <summary>
    /// Generic setting binding. Drop on any GameObject, pick a setting id, and wire
    /// one of the typed UnityEvents to your code. Use this for one-off bindings that
    /// do not warrant a dedicated component.
    /// </summary>
    [AddComponentMenu("Rinval/USM/Bindings/Settings Binding")]
    public sealed class SettingsBinding : SettingsBindingBase
    {
        /// <summary>Serializable bool event for UnityEvent inspector wiring.</summary>
        [System.Serializable] public class BoolEvent : UnityEvent<bool> { }
        /// <summary>Serializable int event for UnityEvent inspector wiring.</summary>
        [System.Serializable] public class IntEvent : UnityEvent<int> { }
        /// <summary>Serializable float event for UnityEvent inspector wiring.</summary>
        [System.Serializable] public class FloatEvent : UnityEvent<float> { }
        /// <summary>Serializable string event for UnityEvent inspector wiring.</summary>
        [System.Serializable] public class StringEvent : UnityEvent<string> { }

        [Tooltip("Fires when a Bool setting's value applies. Wire to e.g. VSync toggles.")]
        [SerializeField] private BoolEvent onBool = new BoolEvent();

        [Tooltip("Fires when an Int or Option setting's value applies.")]
        [SerializeField] private IntEvent onInt = new IntEvent();

        [Tooltip("Fires when a Float setting's value applies.")]
        [SerializeField] private FloatEvent onFloat = new FloatEvent();

        [Tooltip("Fires when a String setting's value applies.")]
        [SerializeField] private StringEvent onString = new StringEvent();

        /// <summary>Bool callback list (useful for code-side hookup).</summary>
        public BoolEvent OnBool => onBool;
        /// <summary>Int callback list.</summary>
        public IntEvent OnInt => onInt;
        /// <summary>Float callback list.</summary>
        public FloatEvent OnFloat => onFloat;
        /// <summary>String callback list.</summary>
        public StringEvent OnString => onString;

        /// <inheritdoc/>
        protected override void OnApply(SettingValue value)
        {
            switch (value.Type)
            {
                case SettingValueType.Bool: onBool?.Invoke(value.AsBool()); break;
                case SettingValueType.Int: onInt?.Invoke(value.AsInt()); break;
                case SettingValueType.Float: onFloat?.Invoke(value.AsFloat()); break;
                case SettingValueType.String: onString?.Invoke(value.AsString()); break;
                case SettingValueType.Option: onInt?.Invoke(value.AsOption()); break;
            }
        }
    }
}
