#if UNITY_LOCALIZATION
using HutongGames.PlayMaker.Localization;
using UnityEditor;
using UnityEditor.Localization;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.PropertyVariants;
using UnityEngine.Localization.PropertyVariants.TrackedObjects;
using UnityEngine.Localization.PropertyVariants.TrackedProperties;
using UnityEngine.Localization.Settings;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace HutongGames.PlayMaker.Editor
{
    [InitializeOnLoad]
    internal static class TrackedFsmComponentEditor
    {
        static TrackedFsmComponentEditor()
        {
            BaseVariableField.ContextMenuOpening -= AddInputMenuItems;
            BaseVariableField.ContextMenuOpening += AddInputMenuItems;
        }

        private static void AddInputMenuItems(DropdownMenu menu, SerializedProperty overrideProperty)
        {
            if (overrideProperty?.serializedObject.targetObject is not BaseFsmComponent component ||
                !overrideProperty.propertyPath.StartsWith("_inputOverrides._editorOnlyList."))
                return;

            var valueProperty = overrideProperty.FindPropertyRelative("_value");
            if (valueProperty == null) return;

            var localizer = component.GetComponent<GameObjectLocalizer>();
            var tracked = localizer?.GetTrackedObject(component);
            if (tracked is TrackedFsmComponent fsmTracker &&
                fsmTracker.GetTrackedProperty(valueProperty.propertyPath) is { } existing)
            {
                menu.AppendAction("Remove Localized Property", _ => RemoveProperty(localizer, fsmTracker, existing));
                return;
            }

            if (tracked is TrackedMonoBehaviourObject oldTracker &&
                oldTracker.GetTrackedProperty(valueProperty.propertyPath) != null)
            {
                menu.AppendAction("Convert PlayMaker Localization", _ => ConvertExistingTracking(localizer));
                return;
            }

            var candidate = new TrackedFsmComponent { Target = component };
            if (!candidate.CanTrackProperty(valueProperty.propertyPath)) return;
            menu.AppendAction("Localize Property", _ => AddProperty(component, valueProperty.propertyPath));
        }

        private static void AddProperty(BaseFsmComponent component, string propertyPath)
        {
            var serializedObject = new SerializedObject(component);
            var valueProperty = serializedObject.FindProperty(propertyPath);
            if (valueProperty == null) return;

            var localizer = component.GetComponent<GameObjectLocalizer>();
            if (localizer != null)
            {
                foreach (var trackedObject in localizer.TrackedObjects)
                    if (trackedObject is TrackedFsmComponent existingTracker &&
                        existingTracker.Target == component &&
                        existingTracker.GetTrackedProperty(propertyPath) != null)
                        return;
            }

            var property = CreateProperty(valueProperty, component);
            if (property == null) return;

            if (localizer == null) localizer = Undo.AddComponent<GameObjectLocalizer>(component.gameObject);

            Undo.RecordObject(localizer, "Localize PlayMaker Input");
            var tracker = GetOrCreateTracker(localizer, component);
            tracker.AddTrackedProperty(property);
            EditorUtility.SetDirty(localizer);
            PrefabUtility.RecordPrefabInstancePropertyModifications(localizer);
        }

        private static TrackedFsmComponent GetOrCreateTracker(GameObjectLocalizer localizer, BaseFsmComponent component)
        {
            foreach (var trackedObject in localizer.TrackedObjects)
                if (trackedObject is TrackedFsmComponent tracker && tracker.Target == component)
                    return tracker;

            var created = new TrackedFsmComponent { Target = component };
            localizer.TrackedObjects.Insert(0, created);
            return created;
        }

        private static ITrackedProperty CreateProperty(SerializedProperty value, BaseFsmComponent component)
        {
            var path = value.propertyPath;
            var projectLocale = LocalizationSettings.ProjectLocale;
            if (projectLocale == null) return null;

            switch (value.propertyType)
            {
                case SerializedPropertyType.String:
                {
                    var table = LocalizationProjectSettings.NewStringTable;
                    var collection = table == null ? null :
                        LocalizationEditorSettings.GetStringTableCollection(table.TableReference);
                    if (collection != null)
                    {
                        var property = new LocalizedStringProperty { PropertyPath = path };
                        Undo.RecordObject(collection.SharedData, "Add localized PlayMaker Input");
                        var entry = collection.SharedData.AddKey();
                        property.LocalizedString.SetReference(table.TableReference, entry.Id);
                        EditorUtility.SetDirty(collection.SharedData);
                        return property;
                    }

                    var direct = new StringTrackedProperty { PropertyPath = path };
                    direct.SetValue(projectLocale.Identifier, value.stringValue);
                    return direct;
                }
                case SerializedPropertyType.ObjectReference:
                {
                    var table = LocalizationProjectSettings.NewAssetTable;
                    var collection = table == null ? null :
                        LocalizationEditorSettings.GetAssetTableCollection(table.TableReference);
                    if (collection != null)
                    {
                        var property = new LocalizedAssetProperty
                        {
                            PropertyPath = path,
                            LocalizedObject = new LocalizedObject()
                        };
                        Undo.RecordObject(collection.SharedData, "Add localized PlayMaker Input");
                        var entry = collection.SharedData.AddKey();
                        property.LocalizedObject.SetReference(table.TableReference, entry.Id);
                        EditorUtility.SetDirty(collection.SharedData);
                        return property;
                    }

                    var variableType = GetInputVariableType(component, path);
                    var direct = new UnityObjectProperty
                    {
                        PropertyPath = path,
                        PropertyType = variableType ?? typeof(Object)
                    };
                    direct.SetValue(projectLocale.Identifier, value.objectReferenceValue);
                    return direct;
                }
                case SerializedPropertyType.Boolean:
                {
                    var property = new BoolTrackedProperty { PropertyPath = path };
                    property.SetValue(projectLocale.Identifier, value.boolValue);
                    return property;
                }
                case SerializedPropertyType.Integer:
                {
                    var property = new IntTrackedProperty { PropertyPath = path };
                    property.SetValue(projectLocale.Identifier, value.intValue);
                    return property;
                }
                case SerializedPropertyType.Float:
                {
                    var property = new FloatTrackedProperty { PropertyPath = path };
                    property.SetValue(projectLocale.Identifier, value.floatValue);
                    return property;
                }
                case SerializedPropertyType.Enum:
                {
                    // Unity's EnumTrackedProperty drawer looks up PropertyPath as a serialized field.
                    // PlayMaker keys are stable GUIDs, so store the enum's integer value directly.
                    var property = new IntTrackedProperty { PropertyPath = path };
                    property.SetValue(projectLocale.Identifier, value.enumValueIndex);
                    return property;
                }
                default:
                    return null;
            }
        }

        private static System.Type GetInputVariableType(BaseFsmComponent component, string path)
        {
            const string prefix = "_inputOverrides._editorOnlyList._items.Array.data[";
            if (!path.StartsWith(prefix, System.StringComparison.Ordinal)) return null;
            var end = path.IndexOf(']', prefix.Length);
            if (end < 0 || !int.TryParse(path.Substring(prefix.Length, end - prefix.Length), out var index) ||
                index < 0 || index >= component.InputOverrides.EditorOnlyList.Count)
                return null;

            return (component.InputOverrides.EditorOnlyList[index] as VariableOverrideItem)?
                .VariableOverride?.Variable?.DataType;
        }

        private static void RemoveProperty(GameObjectLocalizer localizer, TrackedFsmComponent tracker,
            ITrackedProperty property)
        {
            Undo.RecordObject(localizer, "Remove localized PlayMaker Input");
            tracker.RemoveTrackedProperty(property);
            if (tracker.TrackedProperties.Count == 0) localizer.TrackedObjects.Remove(tracker);
            EditorUtility.SetDirty(localizer);
            PrefabUtility.RecordPrefabInstancePropertyModifications(localizer);
        }

        [MenuItem("CONTEXT/GameObjectLocalizer/Convert PlayMaker Variable Tracking")]
        private static void ConvertExistingTracking(MenuCommand command)
        {
            if (command.context is GameObjectLocalizer localizer) ConvertExistingTracking(localizer);
        }

        private static void ConvertExistingTracking(GameObjectLocalizer localizer)
        {
            var converted = 0;
            var oldTrackers = new System.Collections.Generic.List<TrackedMonoBehaviourObject>();
            foreach (var trackedObject in localizer.TrackedObjects)
                if (trackedObject is TrackedMonoBehaviourObject mono &&
                    mono.Target is BaseFsmComponent component && component.gameObject == localizer.gameObject)
                    oldTrackers.Add(mono);

            if (oldTrackers.Count == 0) return;
            Undo.RecordObject(localizer, "Convert PlayMaker Localization");
            foreach (var oldTracker in oldTrackers)
            {
                var component = (BaseFsmComponent)oldTracker.Target;
                var tracker = GetOrCreateTracker(localizer, component);
                var existing = new System.Collections.Generic.List<ITrackedProperty>(oldTracker.TrackedProperties);
                foreach (var property in existing)
                {
                    if (property == null || !tracker.CanTrackProperty(property.PropertyPath)) continue;
                    if (tracker.GetTrackedProperty(property.PropertyPath) != null) continue;

                    oldTracker.RemoveTrackedProperty(property);
                    tracker.AddTrackedProperty(property);
                    converted++;
                }

                if (oldTracker.TrackedProperties.Count == 0) localizer.TrackedObjects.Remove(oldTracker);
            }

            EditorUtility.SetDirty(localizer);
            PrefabUtility.RecordPrefabInstancePropertyModifications(localizer);
            Debug.Log($"Converted {converted} PlayMaker localization properties.", localizer);
        }
    }
}
#endif
