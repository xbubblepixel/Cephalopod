#if UNITY_LOCALIZATION
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;
using UnityEngine.Localization.PropertyVariants;
using UnityEngine.Localization.PropertyVariants.TrackedObjects;
using UnityEngine.Localization.PropertyVariants.TrackedProperties;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

namespace HutongGames.PlayMaker.Localization
{
    /// <summary>
    /// Applies Game Object Localizer variants to PlayMaker variables without rewriting the FSM as JSON.
    /// Property paths use variable GUIDs so reordering controls does not change their target.
    /// </summary>
    [Serializable]
    [CustomTrackedObject(typeof(BaseFsmComponent), true)]
    public sealed class TrackedFsmComponent : TrackedObject
    {
        [Serializable]
        private sealed class VariableName
        {
            public string Key;
            public string Name;
        }

        private const string VariablePrefix = "playmaker.variable.";
        private const string InputPrefix = "playmaker.input.";
        private const string VariableListPrefix = "_fsm._variables._list.Array.data[";
        private const string InputListPrefix = "_inputOverrides._editorOnlyList._items.Array.data[";

        [SerializeField] private List<VariableName> _variableNames = new();
        [NonSerialized] private int _applyGeneration;

        public static string GetVariableKey(SerializableGuid guid) => VariablePrefix + guid;
        public static string GetInputKey(SerializableGuid guid) => InputPrefix + guid;

        public override bool CanTrackProperty(string propertyPath)
        {
#if UNITY_EDITOR
            return TryGetEditorKey(propertyPath, out _);
#else
            return false;
#endif
        }

        public override ITrackedProperty GetTrackedProperty(string propertyPath)
        {
#if UNITY_EDITOR
            SynchronizeInputTracking();
            if (TryGetEditorKey(propertyPath, out var key)) propertyPath = key;
#endif
            return base.GetTrackedProperty(propertyPath);
        }

        public override void AddTrackedProperty(ITrackedProperty trackedProperty)
        {
#if UNITY_EDITOR
            if (TryGetEditorKey(trackedProperty.PropertyPath, out var key))
                trackedProperty.PropertyPath = key;
#endif
            base.AddTrackedProperty(trackedProperty);
#if UNITY_EDITOR
            GetPropertyDisplayName(trackedProperty.PropertyPath);
#endif
        }

        public override ITrackedProperty CreateCustomTrackedProperty(string propertyPath)
        {
#if UNITY_EDITOR
            if (!TryGetEditorKey(propertyPath, out _) || Target is not BaseFsmComponent component)
                return null;

            var value = new UnityEditor.SerializedObject(component).FindProperty(propertyPath);
            if (value?.propertyType == UnityEditor.SerializedPropertyType.Enum)
                return new IntTrackedProperty { PropertyPath = propertyPath };
#endif
            return null;
        }

        public override AsyncOperationHandle ApplyLocale(Locale variantLocale, Locale defaultLocale)
        {
            if (Target is not BaseFsmComponent component || variantLocale == null) return default;

#if UNITY_EDITOR
            SynchronizeInputTracking();
#endif

            var generation = ++_applyGeneration;
            var fallback = defaultLocale != null ? defaultLocale.Identifier : default;
            var pending = new List<AsyncOperationHandle>();

            foreach (var property in TrackedProperties)
            {
                if (property == null || !TryParseKey(property.PropertyPath, out var guid, out _))
                    continue;

                var variable = FindTrackedVariable(component, guid);
                if (variable == null) continue;
                var isInput = IsInput(component, variable, guid);
                if (isInput && component.InputOverrides?.FindOverrideByGuid(guid) == null)
                    continue;

                var activeKey = isInput ? GetInputKey(guid) : GetVariableKey(guid);
                if (property.PropertyPath != activeKey && base.GetTrackedProperty(activeKey) != null)
                    continue;

                // In edit mode a template component's FSM belongs to its shared asset.
                // Only its component-level Input overrides can be localized safely.
                if (!isInput && component is FsmTemplateComponent template && !template.RuntimeInstance)
                    continue;

#if UNITY_EDITOR
                RegisterEditorProperty(component, guid, isInput);
#endif
                switch (property)
                {
                    case LocalizedStringProperty localizedString when !localizedString.LocalizedString.IsEmpty:
                    {
                        localizedString.LocalizedString.LocaleOverride = variantLocale;
                        var operation = localizedString.LocalizedString.GetLocalizedStringAsync();
                        if (operation.IsDone)
                        {
                            ApplyValue(component, guid, isInput, operation.Result);
                            Addressables.Release(operation);
                        }
#if !UNITY_WEBGL
                        else if (localizedString.LocalizedString.WaitForCompletion)
                        {
                            ApplyValue(component, guid, isInput, operation.WaitForCompletion());
                            Addressables.Release(operation);
                        }
#endif
                        else
                        {
                            operation.Completed += handle =>
                            {
                                if (generation == _applyGeneration && Target == component)
                                    ApplyValue(component, guid, isInput, handle.Result);
                            };
                            pending.Add(operation);
                        }
                        break;
                    }
                    case LocalizedAssetProperty localizedAsset when localizedAsset.LocalizedObject != null &&
                                                                 !localizedAsset.LocalizedObject.IsEmpty:
                    {
                        localizedAsset.LocalizedObject.LocaleOverride = variantLocale;
                        var operation = localizedAsset.LocalizedObject.LoadAssetAsObjectAsync();
                        if (operation.IsDone)
                        {
                            ApplyValue(component, guid, isInput, operation.Result);
                            Addressables.Release(operation);
                        }
#if !UNITY_WEBGL
                        else if (localizedAsset.LocalizedObject.WaitForCompletion)
                        {
                            ApplyValue(component, guid, isInput, operation.WaitForCompletion());
                            Addressables.Release(operation);
                        }
#endif
                        else
                        {
                            operation.Completed += handle =>
                            {
                                if (generation == _applyGeneration && Target == component)
                                    ApplyValue(component, guid, isInput, handle.Result);
                            };
                            pending.Add(operation);
                        }
                        break;
                    }
                    case ITrackedPropertyValue<Object> objects when
                        objects.GetValue(variantLocale.Identifier, fallback, out var objectValue):
                        ApplyValue(component, guid, isInput, objectValue);
                        break;
                    case ITrackedPropertyValue<string> strings when
                        strings.GetValue(variantLocale.Identifier, fallback, out var stringValue):
                        ApplyValue(component, guid, isInput, stringValue);
                        break;
                    case ITrackedPropertyValue<bool> booleans when
                        booleans.GetValue(variantLocale.Identifier, fallback, out var boolValue):
                        ApplyValue(component, guid, isInput, boolValue);
                        break;
                    case ITrackedPropertyValue<int> integers when
                        integers.GetValue(variantLocale.Identifier, fallback, out var intValue):
                        ApplyValue(component, guid, isInput,
                            variable.DataType.IsEnum ? Enum.ToObject(variable.DataType, intValue) : intValue);
                        break;
                    case ITrackedPropertyValue<float> floats when
                        floats.GetValue(variantLocale.Identifier, fallback, out var floatValue):
                        ApplyValue(component, guid, isInput, floatValue);
                        break;
                    case ITrackedPropertyValue<double> doubles when
                        doubles.GetValue(variantLocale.Identifier, fallback, out var doubleValue):
                        ApplyValue(component, guid, isInput, doubleValue);
                        break;
                    case ITrackedPropertyValue<long> longs when
                        longs.GetValue(variantLocale.Identifier, fallback, out var longValue):
                        ApplyValue(component, guid, isInput, longValue);
                        break;
                }
            }

            if (pending.Count == 0) return default;

            var group = Addressables.ResourceManager.CreateGenericGroupOperation(pending);
            group.Completed += _ =>
            {
                foreach (var handle in pending)
                    if (handle.IsValid()) Addressables.Release(handle);
            };
            return group;
        }

        private static void ApplyValue(BaseFsmComponent component, SerializableGuid guid, bool isInput, object value)
        {
            var variable = FindTrackedVariable(component, guid);
            if (variable == null) return;

            isInput = IsInput(component, variable, guid);
            if (isInput)
            {
                var input = component.InputOverrides?.FindOverrideByGuid(guid);
                if (input == null) return;
                input.Override.SetValue(value);
                if (!Application.isPlaying) return;
            }

            if (component is FsmTemplateComponent template && !template.RuntimeInstance) return;

            variable.SetValue(value);
        }

        private static IVariable FindTrackedVariable(BaseFsmComponent component, SerializableGuid guid)
        {
            var variables = component.Fsm?.Variables;
            var variable = variables?.FindVariableByGuid(guid);
            return variable != null && variables.Contains(variable) ? variable : null;
        }

        private static bool IsInput(BaseFsmComponent component, IVariable variable, SerializableGuid guid)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) return component.Fsm.Inputs.Contains(variable);
#endif
            return component.InputOverrides?.FindOverrideByGuid(guid) != null;
        }

        private static bool TryParseKey(string path, out SerializableGuid guid, out bool isInput)
        {
            guid = SerializableGuid.None;
            isInput = false;
            if (string.IsNullOrEmpty(path)) return false;

            string hash;
            if (path.StartsWith(InputPrefix, StringComparison.Ordinal))
            {
                isInput = true;
                hash = path.Substring(InputPrefix.Length);
            }
            else if (path.StartsWith(VariablePrefix, StringComparison.Ordinal))
            {
                hash = path.Substring(VariablePrefix.Length);
            }
            else return false;

            if (hash.Length != 32) return false;
            try
            {
                guid = new SerializableGuid(hash);
                return guid != SerializableGuid.None;
            }
            catch (FormatException)
            {
                return false;
            }
        }

#if UNITY_EDITOR
        private void SynchronizeInputTracking()
        {
            if (Application.isPlaying || Target is not FsmComponent component || component.Fsm == null)
                return;

            GameObjectLocalizer localizer = null;
            var changed = false;
            var trackedProperties = new List<ITrackedProperty>(TrackedProperties);
            foreach (var property in trackedProperties)
            {
                if (property == null || !TryParseKey(property.PropertyPath, out var guid, out var wasInput))
                    continue;

                var variable = FindTrackedVariable(component, guid);
                if (variable == null) continue;

                var isInput = component.Fsm.Inputs.Contains(variable);
                if (wasInput == isInput) continue;

                var newKey = isInput ? GetInputKey(guid) : GetVariableKey(guid);
                if (base.GetTrackedProperty(newKey) != null) continue;

                if (!changed)
                {
                    localizer = component.GetComponent<GameObjectLocalizer>();
                    if (localizer != null)
                        UnityEditor.Undo.RecordObject(localizer, "Update PlayMaker Localization Input");
                }

                var oldKey = property.PropertyPath;
                base.RemoveTrackedProperty(property);
                property.PropertyPath = newKey;
                base.AddTrackedProperty(property);

                var remembered = _variableNames?.Find(x => x.Key == oldKey);
                if (remembered != null)
                {
                    var duplicate = _variableNames.Find(x => x.Key == newKey);
                    if (duplicate != null) _variableNames.Remove(duplicate);
                    remembered.Key = newKey;
                }

                changed = true;
            }

            if (changed && localizer != null)
            {
                UnityEditor.EditorUtility.SetDirty(localizer);
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(localizer);
            }
        }

        public string GetPropertyDisplayName(string path)
        {
            var property = base.GetTrackedProperty(path);
            SynchronizeInputTracking();
            if (property != null) path = property.PropertyPath;
            if (!TryParseKey(path, out var guid, out var isInput))
                return path;

            var component = Target as BaseFsmComponent;
            var variable = component != null ? FindTrackedVariable(component, guid) : null;
            if (variable == null)
            {
                var rememberedName = _variableNames?.Find(x => x.Key == path)?.Name;
                return string.IsNullOrEmpty(rememberedName)
                    ? isInput ? "Missing Variable (Input)" : "Missing Variable"
                    : "Missing Variable: " + rememberedName;
            }

            RememberVariableName(path, variable.ShortName);
            if (isInput && (!component.Fsm.Inputs.Contains(variable) ||
                            component.InputOverrides?.FindOverrideByGuid(guid) == null))
                return "Missing Input: " + variable.ShortName;

            return (isInput ? "Input: " : "Variable: ") + variable.ShortName;
        }

        private void RememberVariableName(string path, string name)
        {
            _variableNames ??= new List<VariableName>();
            var remembered = _variableNames.Find(x => x.Key == path);
            if (remembered?.Name == name) return;

            if (remembered == null)
                _variableNames.Add(new VariableName { Key = path, Name = name });
            else
                remembered.Name = name;

            if (Target is BaseFsmComponent component &&
                component.TryGetComponent<UnityEngine.Localization.PropertyVariants.GameObjectLocalizer>(out var localizer))
            {
                UnityEditor.EditorUtility.SetDirty(localizer);
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(localizer);
            }
        }

        private bool TryGetEditorKey(string path, out string key)
        {
            key = null;
            if (Target is not BaseFsmComponent component || component.Fsm == null ||
                string.IsNullOrEmpty(path)) return false;

            if (TryGetArrayIndex(path, VariableListPrefix, out var index) &&
                index < component.Fsm.Variables.Count && path.EndsWith("._value", StringComparison.Ordinal))
            {
                var variable = component.Fsm.Variables[index];
                if (variable == null || variable.Guid == SerializableGuid.None) return false;
                key = component.Fsm.Inputs.Contains(variable)
                    ? GetInputKey(variable.Guid)
                    : GetVariableKey(variable.Guid);
                return true;
            }

            if (TryGetArrayIndex(path, InputListPrefix, out index) &&
                path.EndsWith("._variableOverride._override._value", StringComparison.Ordinal))
            {
                var items = component.InputOverrides?.EditorOnlyList;
                if (items == null || index >= items.Count) return false;
                var item = items[index] as VariableOverrideItem;
                var variable = item?.VariableOverride?.Variable;
                if (variable == null || variable.Guid == SerializableGuid.None) return false;
                key = GetInputKey(variable.Guid);
                return true;
            }

            return false;
        }

        private static bool TryGetArrayIndex(string path, string prefix, out int index)
        {
            index = -1;
            if (!path.StartsWith(prefix, StringComparison.Ordinal)) return false;
            var end = path.IndexOf(']', prefix.Length);
            return end > prefix.Length && int.TryParse(path.Substring(prefix.Length, end - prefix.Length), out index) &&
                   index >= 0;
        }

        private static void RegisterEditorProperty(BaseFsmComponent component, SerializableGuid guid, bool isInput)
        {
            if (Application.isPlaying) return;

            string path;
            if (isInput)
            {
                var index = component.InputOverrides?.IndexOfOverrideByGuid(guid) ?? -1;
                if (index < 0) return;
                path = $"_inputOverrides._overrides.Array.data[{index}]._override._value";
            }
            else
            {
                if (component is FsmTemplateComponent) return;
                var variable = component.Fsm.Variables.FindVariableByGuid(guid);
                var index = component.Fsm.Variables.IndexOf(variable);
                if (index < 0) return;
                path = $"_fsm._variables._list.Array.data[{index}]._value";
            }

            EditorPropertyDriver.RegisterProperty(component, path);
        }
#endif
    }
}
#endif
