using System;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// Attribute that turns a string field in the inspector into a popup of all
    /// registered setting ids. Optional <see cref="ValueType"/> filter narrows the
    /// list to ids with a matching primitive type.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class SettingIdAttribute : PropertyAttribute
    {
        /// <summary>If set, restrict the popup to ids of this type.</summary>
        public SettingValueType? ValueType;

        /// <summary>Default constructor. All ids are listed.</summary>
        public SettingIdAttribute() { }

        /// <summary>Filter constructor. Only ids of the given type are listed.</summary>
        public SettingIdAttribute(SettingValueType valueType) { ValueType = valueType; }
    }
}
