using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Rinval.USM
{
    /// <summary>
    /// Internal engine that owns the live setting values, listener registry,
    /// transient/committed staging, scene-load wiring, and persistence ticking.
    /// </summary>
    /// <remarks>
    /// Exposed via the public <see cref="Settings"/> static facade. Tests and editor
    /// tools may instantiate this directly via <see cref="CreateForTesting"/>.
    /// </remarks>
    internal sealed class SettingsRuntime
    {
        private readonly SettingsConfig config;
        private readonly Dictionary<string, SettingDefinition> definitionsById;
        private readonly Dictionary<string, SettingValue> committed = new Dictionary<string, SettingValue>();
        private readonly Dictionary<string, SettingValue> transients = new Dictionary<string, SettingValue>();
        private readonly Dictionary<string, List<Delegate>> listeners = new Dictionary<string, List<Delegate>>();
        private readonly Dictionary<string, Stack<SettingValue>> overrides = new Dictionary<string, Stack<SettingValue>>();
        private ISettingsSaver saver;
        private bool savePending;
        private float savePendingDeadline;
        private SettingsTicker ticker;

        /// <summary>Fires when any setting changes (committed or transient).</summary>
        public event Action<string> AnyValueChanged;

        /// <summary>Fires when bindings should re-apply (e.g. after a scene load).</summary>
        public event Action SceneReapply;

        /// <summary>Construct a runtime from a config and saver.</summary>
        public SettingsRuntime(SettingsConfig config, ISettingsSaver saver)
        {
            this.config = config != null ? config : ScriptableObject.CreateInstance<SettingsConfig>();
            this.saver = saver ?? new PlayerPrefsSettingsSaver();
            definitionsById = new Dictionary<string, SettingDefinition>(StringComparer.Ordinal);

            foreach (var def in this.config.Definitions)
            {
                if (def == null || string.IsNullOrEmpty(def.Id)) continue;
                if (!definitionsById.ContainsKey(def.Id)) definitionsById[def.Id] = def;
            }

            // Initialize from defaults, then overlay any persisted values.
            foreach (var kv in definitionsById)
            {
                committed[kv.Key] = kv.Value.DefaultValue;
            }

            if (this.saver.TryLoad(this.config.SaveKey, out var loadedSchema, out var loaded))
            {
                if (loadedSchema != 0 && loadedSchema != this.config.SchemaVersion)
                {
                    Debug.Log($"[USM] Saved settings schema version is {loadedSchema}; current is {this.config.SchemaVersion}. Unknown keys will be ignored; missing keys will use defaults.");
                }
                foreach (var kv in loaded)
                {
                    if (definitionsById.TryGetValue(kv.Key, out var def))
                    {
                        committed[kv.Key] = def.Clamp(kv.Value);
                    }
                    // Unknown keys silently ignored (forwards-compat).
                }
            }
        }

        /// <summary>Test factory: build a runtime with no scene-load hooks and no ticker.</summary>
        internal static SettingsRuntime CreateForTesting(SettingsConfig config, ISettingsSaver saver)
        {
            return new SettingsRuntime(config, saver);
        }

        /// <summary>Wire scene-load callbacks and create the ticker game-object for save debounce.</summary>
        public void AttachSceneHooks()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            EnsureTicker();
        }

        /// <summary>Unwire callbacks. Used in tests and on domain reload.</summary>
        public void DetachSceneHooks()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (ticker != null)
            {
                UnityEngine.Object.Destroy(ticker.gameObject);
                ticker = null;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SceneReapply?.Invoke();
        }

        private void EnsureTicker()
        {
            if (ticker != null) return;
            var go = new GameObject("[USM] SettingsTicker");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            ticker = go.AddComponent<SettingsTicker>();
            ticker.OnUpdate = TickSaveDebounce;
        }

        /// <summary>Public read-only access to the active config.</summary>
        public SettingsConfig Config => config;

        /// <summary>True if a setting with the given id is registered.</summary>
        public bool Has(string id) => !string.IsNullOrEmpty(id) && definitionsById.ContainsKey(id);

        /// <summary>Resolve a definition by id; returns null if not registered.</summary>
        public SettingDefinition GetDefinition(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            definitionsById.TryGetValue(id, out var def);
            return def;
        }

        /// <summary>
        /// The effective value bindings see: scene override (if any) takes priority,
        /// then transient (if any), then the committed value. Returns
        /// <see cref="SettingValue.None"/> if the id is not registered.
        /// </summary>
        public SettingValue GetEffective(string id)
        {
            if (overrides.TryGetValue(id, out var stack) && stack.Count > 0) return stack.Peek();
            if (transients.TryGetValue(id, out var t)) return t;
            return committed.TryGetValue(id, out var c) ? c : SettingValue.None;
        }

        /// <summary>
        /// The committed value (what UI surfaces show; ignores transient and overrides).
        /// Returns <see cref="SettingValue.None"/> if the id is not registered.
        /// </summary>
        public SettingValue GetCommitted(string id)
            => committed.TryGetValue(id, out var v) ? v : SettingValue.None;

        /// <summary>Set a value. Behavior depends on the definition's <see cref="SettingDefinition.ApplyImmediately"/> flag.</summary>
        public void Set(string id, SettingValue value)
        {
            if (!definitionsById.TryGetValue(id, out var def)) return;
            value = def.Clamp(value);
            if (def.ApplyImmediately)
            {
                if (committed.TryGetValue(id, out var current) && current.Equals(value)) return;
                committed[id] = value;
                NotifyChanged(id);
                ScheduleSave();
            }
            else
            {
                if (transients.TryGetValue(id, out var t) && t.Equals(value)) return;
                if (committed.TryGetValue(id, out var c) && c.Equals(value))
                {
                    transients.Remove(id);
                    NotifyChanged(id);
                    return;
                }
                transients[id] = value;
                NotifyChanged(id);
            }
        }

        /// <summary>Set a transient value regardless of the definition's apply-immediately flag.</summary>
        public void SetTransient(string id, SettingValue value)
        {
            if (!definitionsById.TryGetValue(id, out var def)) return;
            value = def.Clamp(value);
            if (committed.TryGetValue(id, out var c) && c.Equals(value))
            {
                transients.Remove(id);
            }
            else
            {
                transients[id] = value;
            }
            NotifyChanged(id);
        }

        /// <summary>Commit all transient values and trigger save.</summary>
        public void Confirm()
        {
            if (transients.Count == 0) return;
            foreach (var kv in transients) committed[kv.Key] = kv.Value;
            var keys = new List<string>(transients.Keys);
            transients.Clear();
            foreach (var k in keys) NotifyChanged(k);
            ScheduleSave();
        }

        /// <summary>Discard all transient values and notify listeners so UI snaps back.</summary>
        public void Revert()
        {
            if (transients.Count == 0) return;
            var keys = new List<string>(transients.Keys);
            transients.Clear();
            foreach (var k in keys) NotifyChanged(k);
        }

        /// <summary>True if any transient values are pending confirmation.</summary>
        public bool HasPendingChanges => transients.Count > 0;

        /// <summary>Reset every setting in a category to its default.</summary>
        public void ResetCategory(SettingCategory category)
        {
            foreach (var kv in definitionsById)
            {
                if (kv.Value.Category != category) continue;
                committed[kv.Key] = kv.Value.DefaultValue;
                transients.Remove(kv.Key);
                NotifyChanged(kv.Key);
            }
            ScheduleSave();
        }

        /// <summary>Reset every registered setting to its default.</summary>
        public void ResetAll()
        {
            foreach (var kv in definitionsById)
            {
                committed[kv.Key] = kv.Value.DefaultValue;
            }
            transients.Clear();
            foreach (var kv in definitionsById) NotifyChanged(kv.Key);
            ScheduleSave();
        }

        /// <summary>
        /// Push a scene-scoped override that takes priority over the player's value
        /// for binding purposes. UI surfaces continue to show the committed value.
        /// </summary>
        public void PushOverride(string id, SettingValue value)
        {
            if (!definitionsById.TryGetValue(id, out var def)) return;
            value = def.Clamp(value);
            if (!overrides.TryGetValue(id, out var stack))
            {
                stack = new Stack<SettingValue>();
                overrides[id] = stack;
            }
            stack.Push(value);
            NotifyChanged(id);
        }

        /// <summary>Pop the most recent scene-scoped override for the given id.</summary>
        public void PopOverride(string id)
        {
            if (!overrides.TryGetValue(id, out var stack) || stack.Count == 0) return;
            stack.Pop();
            if (stack.Count == 0) overrides.Remove(id);
            NotifyChanged(id);
        }

        /// <summary>Subscribe to value-changed notifications for a single setting.</summary>
        public void Subscribe<T>(string id, Action<T> handler)
        {
            if (handler == null || string.IsNullOrEmpty(id)) return;
            if (!listeners.TryGetValue(id, out var list))
            {
                list = new List<Delegate>(2);
                listeners[id] = list;
            }
            list.Add(handler);
        }

        /// <summary>Unsubscribe a previously-registered handler.</summary>
        public void Unsubscribe<T>(string id, Action<T> handler)
        {
            if (handler == null || string.IsNullOrEmpty(id)) return;
            if (!listeners.TryGetValue(id, out var list)) return;
            list.Remove(handler);
            if (list.Count == 0) listeners.Remove(id);
        }

        private void NotifyChanged(string id)
        {
            if (listeners.TryGetValue(id, out var list))
            {
                var effective = GetEffective(id);
                // Iterate over a snapshot in case a handler unsubscribes during dispatch.
                var snapshot = list.ToArray();
                for (int i = 0; i < snapshot.Length; i++)
                {
                    DispatchTyped(snapshot[i], effective);
                }
            }
            AnyValueChanged?.Invoke(id);
        }

        private static void DispatchTyped(Delegate handler, SettingValue value)
        {
            try
            {
                switch (handler)
                {
                    case Action<bool> b: b(value.Type == SettingValueType.Bool ? value.AsBool() : default); break;
                    case Action<int> i:
                        i(value.Type == SettingValueType.Int || value.Type == SettingValueType.Option ? value.AsInt() : 0);
                        break;
                    case Action<float> f: f(value.Type == SettingValueType.Float ? value.AsFloat() : 0f); break;
                    case Action<string> s: s(value.Type == SettingValueType.String ? value.AsString() : string.Empty); break;
                    case Action<SettingValue> raw: raw(value); break;
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        /// <summary>Force a synchronous save now, ignoring debounce.</summary>
        public void SaveNow()
        {
            saver.Save(config.SaveKey, config.SchemaVersion, committed);
            savePending = false;
        }

        /// <summary>Force a load now (used for tests or remote-config sync).</summary>
        public void LoadNow()
        {
            if (!saver.TryLoad(config.SaveKey, out _, out var loaded)) return;
            foreach (var kv in loaded)
            {
                if (definitionsById.TryGetValue(kv.Key, out var def))
                {
                    var clamped = def.Clamp(kv.Value);
                    if (!committed.TryGetValue(kv.Key, out var current) || !current.Equals(clamped))
                    {
                        committed[kv.Key] = clamped;
                        NotifyChanged(kv.Key);
                    }
                }
            }
        }

        /// <summary>Replace the active saver. Used by integrations (cloud, file, etc.).</summary>
        public void SetSaver(ISettingsSaver newSaver)
        {
            saver = newSaver ?? new PlayerPrefsSettingsSaver();
        }

        /// <summary>Export committed values as a JSON string.</summary>
        public string ExportJson() => SettingsJson.Serialize(config.SchemaVersion, committed);

        /// <summary>Import values from a JSON string. Returns true on a successful parse.</summary>
        public bool ImportJson(string json)
        {
            if (!SettingsJson.TryDeserialize(json, out _, out var loaded)) return false;
            foreach (var kv in loaded)
            {
                if (definitionsById.TryGetValue(kv.Key, out var def))
                {
                    var clamped = def.Clamp(kv.Value);
                    if (!committed.TryGetValue(kv.Key, out var current) || !current.Equals(clamped))
                    {
                        committed[kv.Key] = clamped;
                        NotifyChanged(kv.Key);
                    }
                }
            }
            ScheduleSave();
            return true;
        }

        /// <summary>Snapshot of all currently-committed values, keyed by id. Read-only.</summary>
        public IReadOnlyDictionary<string, SettingValue> CommittedSnapshot => committed;

        /// <summary>Iterate every registered setting definition.</summary>
        public IEnumerable<SettingDefinition> AllDefinitions
        {
            get
            {
                foreach (var kv in definitionsById) yield return kv.Value;
            }
        }

        private void ScheduleSave()
        {
            if (!config.AutoSave) return;
            savePending = true;
            savePendingDeadline = Time.unscaledTime + config.AutoSaveDebounceSeconds;
        }

        private void TickSaveDebounce()
        {
            if (!savePending) return;
            if (Time.unscaledTime < savePendingDeadline) return;
            SaveNow();
        }
    }

    /// <summary>
    /// Tiny MonoBehaviour used by the runtime to receive Update() callbacks
    /// for save-debounce ticking and apply/revert countdowns. Runs late so
    /// any same-frame writes have already been recorded before the debounce check.
    /// </summary>
    [DefaultExecutionOrder(32000)]
    internal sealed class SettingsTicker : MonoBehaviour
    {
        public Action OnUpdate;
        private void Update() => OnUpdate?.Invoke();
    }
}
