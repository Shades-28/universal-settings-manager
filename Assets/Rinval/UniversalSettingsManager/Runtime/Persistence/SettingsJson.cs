using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Rinval.USM
{
    /// <summary>
    /// Minimal, zero-dependency JSON encoder/decoder for the settings system's
    /// persistence and import/export use cases. Handles only the subset of JSON
    /// the settings system produces (object with string keys, primitive values).
    /// </summary>
    /// <remarks>
    /// We deliberately do not use <see cref="UnityEngine.JsonUtility"/> because it
    /// cannot serialize <c>Dictionary&lt;string, T&gt;</c> directly, and we want
    /// the saved format to remain simple, human-readable, and stable across Unity
    /// versions. Keys never contain control characters by construction (setting ids
    /// are validated), so the encoder skips unicode escapes and only handles the
    /// minimum-required string escaping.
    /// </remarks>
    internal static class SettingsJson
    {
        private const string SchemaVersionKey = "__schema";

        /// <summary>
        /// Serialize a settings dictionary to a JSON object string.
        /// </summary>
        public static string Serialize(int schemaVersion, IReadOnlyDictionary<string, SettingValue> values)
        {
            var sb = new StringBuilder(256);
            sb.Append('{');
            sb.Append('"').Append(SchemaVersionKey).Append("\":").Append(schemaVersion.ToString(CultureInfo.InvariantCulture));
            if (values != null)
            {
                foreach (var kv in values)
                {
                    sb.Append(',');
                    AppendString(sb, kv.Key);
                    sb.Append(':');
                    AppendValue(sb, kv.Value);
                }
            }
            sb.Append('}');
            return sb.ToString();
        }

        /// <summary>
        /// Deserialize a JSON object string into a settings dictionary.
        /// Returns false on parse error.
        /// </summary>
        public static bool TryDeserialize(string json, out int schemaVersion, out Dictionary<string, SettingValue> values)
        {
            schemaVersion = 0;
            values = new Dictionary<string, SettingValue>();
            if (string.IsNullOrEmpty(json)) return false;

            try
            {
                int i = 0;
                SkipWs(json, ref i);
                if (i >= json.Length || json[i] != '{') return false;
                i++;
                SkipWs(json, ref i);
                if (i < json.Length && json[i] == '}') return true;

                while (i < json.Length)
                {
                    SkipWs(json, ref i);
                    if (!TryReadString(json, ref i, out var key)) return false;
                    SkipWs(json, ref i);
                    if (i >= json.Length || json[i] != ':') return false;
                    i++;
                    SkipWs(json, ref i);

                    if (key == SchemaVersionKey)
                    {
                        if (!TryReadNumber(json, ref i, out var versionFloat)) return false;
                        schemaVersion = (int)versionFloat;
                    }
                    else
                    {
                        if (!TryReadValue(json, ref i, out var value)) return false;
                        values[key] = value;
                    }

                    SkipWs(json, ref i);
                    if (i < json.Length && json[i] == ',') { i++; continue; }
                    if (i < json.Length && json[i] == '}') return true;
                    return false;
                }
                return false;
            }
            catch
            {
                values = new Dictionary<string, SettingValue>();
                return false;
            }
        }

        private static void AppendString(StringBuilder sb, string s)
        {
            sb.Append('"');
            if (!string.IsNullOrEmpty(s))
            {
                for (int i = 0; i < s.Length; i++)
                {
                    char c = s[i];
                    switch (c)
                    {
                        case '"': sb.Append("\\\""); break;
                        case '\\': sb.Append("\\\\"); break;
                        case '\b': sb.Append("\\b"); break;
                        case '\f': sb.Append("\\f"); break;
                        case '\n': sb.Append("\\n"); break;
                        case '\r': sb.Append("\\r"); break;
                        case '\t': sb.Append("\\t"); break;
                        default:
                            if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                            else sb.Append(c);
                            break;
                    }
                }
            }
            sb.Append('"');
        }

        private static void AppendValue(StringBuilder sb, SettingValue v)
        {
            switch (v.Type)
            {
                case SettingValueType.Bool:
                    sb.Append(v.AsBool() ? "true" : "false");
                    break;
                case SettingValueType.Int:
                case SettingValueType.Option:
                    sb.Append(v.AsInt().ToString(CultureInfo.InvariantCulture));
                    break;
                case SettingValueType.Float:
                    sb.Append(v.AsFloat().ToString("R", CultureInfo.InvariantCulture));
                    break;
                case SettingValueType.String:
                    AppendString(sb, v.AsString());
                    break;
                default:
                    sb.Append("null");
                    break;
            }
        }

        private static void SkipWs(string s, ref int i)
        {
            while (i < s.Length)
            {
                char c = s[i];
                if (c == ' ' || c == '\t' || c == '\n' || c == '\r') i++;
                else break;
            }
        }

        private static bool TryReadString(string s, ref int i, out string result)
        {
            result = null;
            if (i >= s.Length || s[i] != '"') return false;
            i++;
            var sb = new StringBuilder();
            while (i < s.Length)
            {
                char c = s[i++];
                if (c == '"') { result = sb.ToString(); return true; }
                if (c == '\\')
                {
                    if (i >= s.Length) return false;
                    char esc = s[i++];
                    switch (esc)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            if (i + 4 > s.Length) return false;
                            var hex = s.Substring(i, 4);
                            if (!int.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var code)) return false;
                            sb.Append((char)code);
                            i += 4;
                            break;
                        default: return false;
                    }
                }
                else sb.Append(c);
            }
            return false;
        }

        private static bool TryReadNumber(string s, ref int i, out double result)
        {
            int start = i;
            if (i < s.Length && (s[i] == '-' || s[i] == '+')) i++;
            while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.' || s[i] == 'e' || s[i] == 'E' || s[i] == '+' || s[i] == '-'))
                i++;
            var slice = s.Substring(start, i - start);
            return double.TryParse(slice, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        }

        private static bool TryReadValue(string s, ref int i, out SettingValue value)
        {
            value = default;
            if (i >= s.Length) return false;
            char c = s[i];
            if (c == '"')
            {
                if (!TryReadString(s, ref i, out var str)) return false;
                value = SettingValue.String(str);
                return true;
            }
            if (c == 't' || c == 'f')
            {
                if (i + 4 <= s.Length && s.Substring(i, 4) == "true") { i += 4; value = SettingValue.Bool(true); return true; }
                if (i + 5 <= s.Length && s.Substring(i, 5) == "false") { i += 5; value = SettingValue.Bool(false); return true; }
                return false;
            }
            if (c == 'n')
            {
                if (i + 4 <= s.Length && s.Substring(i, 4) == "null") { i += 4; value = SettingValue.String(string.Empty); return true; }
                return false;
            }
            if (c == '-' || char.IsDigit(c))
            {
                int start = i;
                if (!TryReadNumber(s, ref i, out var n)) return false;
                var slice = s.Substring(start, i - start);
                if (slice.Contains(".") || slice.Contains("e") || slice.Contains("E"))
                {
                    value = SettingValue.Float((float)n);
                }
                else
                {
                    value = SettingValue.Int((int)n);
                }
                return true;
            }
            return false;
        }
    }
}
