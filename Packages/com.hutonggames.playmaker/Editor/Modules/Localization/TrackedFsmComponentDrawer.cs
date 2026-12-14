#if UNITY_LOCALIZATION
using HutongGames.PlayMaker.Localization;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization.PropertyVariants;
using UnityEngine.Localization.Settings;

namespace HutongGames.PlayMaker.Editor
{
    [CustomPropertyDrawer(typeof(TrackedFsmComponent))]
    internal sealed class TrackedFsmComponentDrawer : PropertyDrawer
    {
        private static readonly GUIContent TrackedPropertiesLabel = new("Tracked Properties");

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var lineHeight = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            position.height = EditorGUIUtility.singleLineHeight;
            property.isExpanded = EditorGUI.Foldout(position, property.isExpanded, label, true);
            if (!property.isExpanded) return;

            EditorGUI.indentLevel++;
            position.y += lineHeight;

            var collection = property.FindPropertyRelative("m_TrackedProperties");
            collection.isExpanded = EditorGUI.Foldout(position, collection.isExpanded, TrackedPropertiesLabel, true);
            if (!collection.isExpanded)
            {
                EditorGUI.indentLevel--;
                return;
            }

            var tracker = property.managedReferenceValue as TrackedFsmComponent;
            var items = collection.FindPropertyRelative("items");
            EditorGUI.indentLevel++;
            position.y += lineHeight;

            for (var i = 0; i < items.arraySize; i++)
            {
                var item = items.GetArrayElementAtIndex(i);
                var path = item.FindPropertyRelative("m_PropertyPath")?.stringValue;
                var name = tracker?.GetPropertyDisplayName(path) ?? path;
                var height = GetItemHeight(item);
                var itemRect = new Rect(position.x, position.y, position.width - 20, height);
                DrawItem(itemRect, item, new GUIContent(name));

                var removeRect = new Rect(position.xMax - 18, position.y, 18,
                    EditorGUIUtility.singleLineHeight);
                if (GUI.Button(removeRect, GUIContent.none, "OL Minus"))
                {
                    items.DeleteArrayElementAtIndex(i);
                    break;
                }

                position.y += height + EditorGUIUtility.standardVerticalSpacing;
            }

            EditorGUI.indentLevel -= 2;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var lineHeight = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            var height = lineHeight;
            if (!property.isExpanded) return height;

            height += lineHeight;
            var collection = property.FindPropertyRelative("m_TrackedProperties");
            if (!collection.isExpanded) return height;

            var items = collection.FindPropertyRelative("items");
            for (var i = 0; i < items.arraySize; i++)
                height += GetItemHeight(items.GetArrayElementAtIndex(i)) + EditorGUIUtility.standardVerticalSpacing;
            return height;
        }

        private static float GetItemHeight(SerializedProperty item)
        {
            var localized = item.FindPropertyRelative("m_Localized");
            if (localized != null) return EditorGUI.GetPropertyHeight(localized, true);

            var height = EditorGUIUtility.singleLineHeight;
            if (item.isExpanded)
                height += LocalizationEditorSettings.GetLocales().Count *
                    (EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing);
            return height;
        }

        private static void DrawItem(Rect position, SerializedProperty item, GUIContent label)
        {
            var localized = item.FindPropertyRelative("m_Localized");
            if (localized != null)
            {
                EditorGUI.PropertyField(position, localized, label, true);
                return;
            }

            position.height = EditorGUIUtility.singleLineHeight;
            item.isExpanded = EditorGUI.Foldout(position, item.isExpanded, label, true);
            if (!item.isExpanded) return;

            var variants = item.FindPropertyRelative("m_VariantData");
            if (variants == null) return;

            EditorGUI.indentLevel++;
            foreach (var locale in LocalizationEditorSettings.GetLocales())
            {
                position.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
                var index = FindVariant(variants, locale.Identifier.Code);
                if (index < 0)
                {
                    if (GUI.Button(EditorGUI.PrefixLabel(position, new GUIContent(locale.LocaleName)), "Add Variant"))
                    {
                        var variant = variants.GetArrayElementAtIndex(variants.arraySize++);
                        variant.FindPropertyRelative("localeIdentifier.m_Code").stringValue = locale.Identifier.Code;
                    }
                    continue;
                }

                var value = variants.GetArrayElementAtIndex(index).FindPropertyRelative("value");
                var valueRect = new Rect(position.x, position.y, position.width - 20, position.height);
                EditorGUI.BeginChangeCheck();
                EditorGUI.PropertyField(valueRect, value, new GUIContent(locale.LocaleName));
                if (EditorGUI.EndChangeCheck() &&
                    LocalizationSettings.SelectedLocale == locale &&
                    item.serializedObject.targetObject is GameObjectLocalizer localizer)
                {
                    item.serializedObject.ApplyModifiedProperties();
                    localizer.ApplyLocaleVariant(locale);
                }

                var removeRect = new Rect(position.xMax - 18, position.y, 18, position.height);
                if (GUI.Button(removeRect, GUIContent.none, "OL Minus"))
                {
                    variants.DeleteArrayElementAtIndex(index);
                    break;
                }
            }
            EditorGUI.indentLevel--;
        }

        private static int FindVariant(SerializedProperty variants, string localeCode)
        {
            for (var i = 0; i < variants.arraySize; i++)
            {
                var code = variants.GetArrayElementAtIndex(i)
                    .FindPropertyRelative("localeIdentifier.m_Code");
                if (code?.stringValue == localeCode) return i;
            }
            return -1;
        }
    }
}
#endif
