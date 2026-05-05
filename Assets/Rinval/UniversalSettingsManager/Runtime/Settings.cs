using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rinval.USM
{
    /// <summary>
    /// The single public entry point to the Universal Settings Manager.
    /// All gameplay code, UI, and bindings interact with the system through this facade.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The runtime initializes itself before the first scene loads (see
    /// <see cref="RuntimeBoot"/>) using the <see cref="SettingsConfig"/> asset at
    /// <c>Resources/Rinval/USM/DefaultSettingsConfig</c>. To use a different config,
    /// call <see cref="UseConfig"/> from a script with
    /// <c>[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]</c>
    /// or assign one in the Editor's USM startup settings.
    /// </para>
    /// <para>
    /// The facade is thread-affine to the Unity main thread. Calls from background
    /// threads are not supported.
    /// </para>
    /// </remarks>
    public static class Settings
    {
        private static SettingsRuntime runtime;
        private static SettingsConfig deferredConfig;
        private static ISettingsSaver deferredSaver;
        private static readonly HashSet<string> warnedMissingIds = new HashSet<string>(StringComparer.Ordinal);

        private static void WarnMissingId(string id, string callSite)
        {
            if (string.IsNullOrEmpty(id) || !warnedMissingIds.Add(id)) return;
            Debug.LogWarning($"[USM] {callSite}: setting id '{id}' is not registered in the active config. Returning default. (This warning shows once per id.)");
        }

        /// <summary>Fires whenever any setting changes (committed or transient).</summary>
        /// <remarks>
        /// The string argument is the setting id. Prefer per-id <see cref="OnChanged{T}"/>
        /// subscriptions for live UI updates; this event is intended for editor tooling
        /// and debug overlays.
        /// </remarks>
        public static event Action<string> AnyChanged
        {
            add { EnsureInitialized(); runtime.AnyValueChanged += value; }
            remove { if (runtime != null) runtime.AnyValueChanged -= value; }
        }

        /// <summary>Fires after a scene loads, when all bindings should reapply.</summary>
        public static event Action SceneReapply
        {
            add { EnsureInitialized(); runtime.SceneReapply += value; }
            remove { if (runtime != null) runtime.SceneReapply -= value; }
        }

        /// <summary>
        /// True when the runtime has been initialized. Equivalent to "the first call to
        /// any other API on this class will not need to bootstrap." Useful for early
        /// scripts that want to defer setting access.
        /// </summary>
        public static bool IsInitialized => runtime != null;

        /// <summary>The active configuration asset.</summary>
        public static SettingsConfig Config
        {
            get { EnsureInitialized(); return runtime.Config; }
        }

        /// <summary>
        /// Override the configuration asset before first access. Has no effect if the
        /// runtime is already initialized.
        /// </summary>
        public static void UseConfig(SettingsConfig config)
        {
            if (runtime != null) return;
            deferredConfig = config;
        }

        /// <summary>
        /// Override the persistence backend before first access. Has no effect if the
        /// runtime is already initialized. Pass null to restore the PlayerPrefs default.
        /// </summary>
        public static void UseSaver(ISettingsSaver saver)
        {
            if (runtime != null)
            {
                runtime.SetSaver(saver);
                return;
            }
            deferredSaver = saver;
        }

        /// <summary>True if a setting with the given id is registered.</summary>
        public static bool Has(string id)
        {
            EnsureInitialized();
            return runtime.Has(id);
        }

        /// <summary>Resolve the definition for a setting id, or null if not registered.</summary>
        public static SettingDefinition GetDefinition(string id)
        {
            EnsureInitialized();
            return runtime.GetDefinition(id);
        }

        /// <summary>
        /// Read the effective value as a raw <see cref="SettingValue"/> without type
        /// conversion. Used by bindings that need to dispatch on the underlying type.
        /// Returns <see cref="SettingValue.None"/> if the id is not registered.
        /// </summary>
        public static SettingValue GetRaw(string id)
        {
            EnsureInitialized();
            return runtime.GetEffective(id);
        }

        /// <summary>All registered setting definitions.</summary>
        public static IEnumerable<SettingDefinition> AllDefinitions
        {
            get { EnsureInitialized(); return runtime.AllDefinitions; }
        }

        /// <summary>
        /// Read the effective value of a setting (the value bindings see).
        /// Returns the type's default if the setting is not registered, and logs a
        /// one-shot warning naming the missing id.
        /// </summary>
        /// <typeparam name="T">One of <c>bool</c>, <c>int</c>, <c>float</c>, <c>string</c>.</typeparam>
        public static T Get<T>(string id)
        {
            EnsureInitialized();
            var v = runtime.GetEffective(id);
            if (v.IsNone) { WarnMissingId(id, nameof(Get)); return default; }
            return ConvertOut<T>(v);
        }

        /// <summary>
        /// Read the committed (saved-or-savable) value of a setting, ignoring any
        /// transient or override layered on top. Returns the type's default if the id
        /// is not registered.
        /// </summary>
        public static T GetCommitted<T>(string id)
        {
            EnsureInitialized();
            var v = runtime.GetCommitted(id);
            if (v.IsNone) { WarnMissingId(id, nameof(GetCommitted)); return default; }
            return ConvertOut<T>(v);
        }

        /// <summary>
        /// Write a value to a setting. Bindings, listeners, and (if configured) the
        /// auto-save scheduler are notified immediately.
        /// </summary>
        public static void Set<T>(string id, T value)
        {
            EnsureInitialized();
            var def = runtime.GetDefinition(id);
            if (def == null) { WarnMissingId(id, nameof(Set)); return; }
            runtime.Set(id, ConvertIn(def, value));
        }

        /// <summary>
        /// Stage a value as transient. Bindings see it, but it is not persisted until
        /// <see cref="Confirm"/> is called. <see cref="Revert"/> discards it.
        /// </summary>
        public static void SetTransient<T>(string id, T value)
        {
            EnsureInitialized();
            var def = runtime.GetDefinition(id);
            if (def == null) { WarnMissingId(id, nameof(SetTransient)); return; }
            runtime.SetTransient(id, ConvertIn(def, value));
        }

        /// <summary>True if any transient values are pending confirmation.</summary>
        public static bool HasPendingChanges
        {
            get { EnsureInitialized(); return runtime.HasPendingChanges; }
        }

        /// <summary>Commit all transient values and trigger save.</summary>
        public static void Confirm()
        {
            EnsureInitialized();
            runtime.Confirm();
        }

        /// <summary>Discard all transient values; bindings re-apply the committed value.</summary>
        public static void Revert()
        {
            EnsureInitialized();
            runtime.Revert();
        }

        /// <summary>Reset every setting in the given category to its default.</summary>
        public static void ResetCategory(SettingCategory category)
        {
            EnsureInitialized();
            runtime.ResetCategory(category);
        }

        /// <summary>Reset every registered setting to its default.</summary>
        public static void ResetAll()
        {
            EnsureInitialized();
            runtime.ResetAll();
        }

        /// <summary>
        /// Subscribe to changes for one setting. The handler runs on the main thread
        /// whenever the effective value changes (committed, transient, or override).
        /// </summary>
        /// <returns>An <see cref="IDisposable"/> that unsubscribes on dispose.</returns>
        public static IDisposable OnChanged<T>(string id, Action<T> handler)
        {
            EnsureInitialized();
            runtime.Subscribe(id, handler);
            return new Subscription<T>(id, handler);
        }

        /// <summary>Unsubscribe a handler previously registered via <see cref="OnChanged{T}"/>.</summary>
        public static void OffChanged<T>(string id, Action<T> handler)
        {
            if (runtime == null) return;
            runtime.Unsubscribe(id, handler);
        }

        /// <summary>Force an immediate save, bypassing the auto-save debounce window.</summary>
        public static void Save()
        {
            EnsureInitialized();
            runtime.SaveNow();
        }

        /// <summary>Force a reload from the persistence backend, overlaying any new values onto live state.</summary>
        public static void Load()
        {
            EnsureInitialized();
            runtime.LoadNow();
        }

        /// <summary>Export all committed values as a JSON string.</summary>
        public static string ExportJson()
        {
            EnsureInitialized();
            return runtime.ExportJson();
        }

        /// <summary>Import committed values from a JSON string. Returns true on a successful parse.</summary>
        public static bool ImportJson(string json)
        {
            EnsureInitialized();
            return runtime.ImportJson(json);
        }

        /// <summary>
        /// Push a scene-scoped override that takes priority for binding propagation.
        /// UI surfaces continue to display the player's chosen value. Pop with
        /// <see cref="PopOverride"/> when the scene unloads.
        /// </summary>
        public static void PushOverride<T>(string id, T value)
        {
            EnsureInitialized();
            var def = runtime.GetDefinition(id);
            if (def == null) { WarnMissingId(id, nameof(PushOverride)); return; }
            runtime.PushOverride(id, ConvertIn(def, value));
        }

        /// <summary>Pop the most recent override pushed for the given setting id.</summary>
        public static void PopOverride(string id)
        {
            EnsureInitialized();
            runtime.PopOverride(id);
        }

        /// <summary>
        /// Force the runtime to initialize now. Normally called automatically on
        /// <see cref="RuntimeInitializeLoadType.BeforeSceneLoad"/>; use this only when
        /// you need to access settings from a script that runs even earlier.
        /// </summary>
        public static void EnsureInitialized()
        {
            if (runtime != null) return;
            var config = deferredConfig != null
                ? deferredConfig
                : Resources.Load<SettingsConfig>(SettingsConfig.DefaultResourcePath);
            if (config == null)
            {
                // Fallback: empty in-memory config. Useful for tests and brand-new projects
                // that have not yet created a config asset.
                config = ScriptableObject.CreateInstance<SettingsConfig>();
                config.hideFlags = HideFlags.HideAndDontSave;
            }
            runtime = new SettingsRuntime(config, deferredSaver);
            if (Application.isPlaying) runtime.AttachSceneHooks();
            deferredConfig = null;
            deferredSaver = null;
        }

        /// <summary>
        /// Tear down the runtime. Used by tests and on domain reload to avoid
        /// duplicate scene-load subscriptions.
        /// </summary>
        internal static void ResetForDomainReload()
        {
            if (runtime != null)
            {
                runtime.DetachSceneHooks();
                runtime = null;
            }
            deferredConfig = null;
            deferredSaver = null;
            warnedMissingIds.Clear();
        }

        // ----- Type conversion helpers -----

        private static SettingValue ConvertIn<T>(SettingDefinition def, T value)
        {
            switch (def.Type)
            {
                case SettingValueType.Bool: return SettingValue.Bool(ToBool(value));
                case SettingValueType.Int: return SettingValue.Int(ToInt(value));
                case SettingValueType.Float: return SettingValue.Float(ToFloat(value));
                case SettingValueType.String: return SettingValue.String(value as string ?? value?.ToString() ?? string.Empty);
                case SettingValueType.Option: return SettingValue.Option(ToInt(value));
                default: return default;
            }
        }

        private static T ConvertOut<T>(SettingValue v)
        {
            object boxed;
            switch (v.Type)
            {
                case SettingValueType.Bool: boxed = v.AsBool(); break;
                case SettingValueType.Int: boxed = v.AsInt(); break;
                case SettingValueType.Float: boxed = v.AsFloat(); break;
                case SettingValueType.String: boxed = v.AsString(); break;
                case SettingValueType.Option: boxed = v.AsOption(); break;
                default: boxed = default(T); break;
            }
            if (boxed is T tv) return tv;
            try { return (T)Convert.ChangeType(boxed, typeof(T)); }
            catch { return default; }
        }

        private static bool ToBool(object o)
        {
            if (o is bool b) return b;
            if (o is int i) return i != 0;
            if (o is float f) return f != 0f;
            if (o is string s) return bool.TryParse(s, out var bv) && bv;
            return false;
        }

        private static int ToInt(object o)
        {
            if (o is int i) return i;
            if (o is bool b) return b ? 1 : 0;
            if (o is float f) return Mathf.RoundToInt(f);
            if (o is string s && int.TryParse(s, out var iv)) return iv;
            return 0;
        }

        private static float ToFloat(object o)
        {
            if (o is float f) return f;
            if (o is int i) return i;
            if (o is bool b) return b ? 1f : 0f;
            if (o is string s && float.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var fv)) return fv;
            return 0f;
        }

        private sealed class Subscription<T> : IDisposable
        {
            private readonly string id;
            private Action<T> handler;
            public Subscription(string id, Action<T> handler) { this.id = id; this.handler = handler; }
            public void Dispose()
            {
                if (handler == null) return;
                runtime?.Unsubscribe(id, handler);
                handler = null;
            }
        }
    }
}
