using System;
using Extensions.EditorTools;
using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>Any property, children drawn one by one so managed references keep their type menus.</summary> */
    internal static class FieldView
    {
        #region Public API

        /** <summary>Draws a property by its kind.</summary> */
        public static void Draw(Painter painter, SerializedProperty property) => Draw(painter, property, null, null);

        /** <summary>Draws a property under another name, noting what 0 means in it.</summary> */
        public static void Draw(Painter painter, SerializedProperty property, string name, string zero)
        {
            if (property.propertyType == SerializedPropertyType.ManagedReference) Reference(painter, property, name);
            else if (property.isArray && property.propertyType != SerializedPropertyType.String)
                Array(painter, property);
            else if (property.propertyType == SerializedPropertyType.Generic && property.hasVisibleChildren)
                Group(painter, property);
            else Leaf(painter, property, name, zero);
        }

        /** <summary>Draws a child of a property by name, with the name and zero note an option's fields have.</summary> */
        public static void Named(Painter painter, SerializedProperty parent, string name) =>
            Draw(painter, parent.FindPropertyRelative(name), FieldNames.Option(name), FieldModes.ZeroText(name));

        /** <summary>Draws each visible child, renamed where asked.</summary> */
        public static void Children(Painter painter, SerializedProperty property, Func<string, string> rename = null)
        {
            var child = property.Copy();
            var end = property.GetEndProperty();
            if (!child.NextVisible(true)) return;
            while (!SerializedProperty.EqualContents(child, end))
            {
                Draw(painter, child.Copy(), rename?.Invoke(child.name), null);
                if (!child.NextVisible(false)) return;
            }
        }

        /** <summary>A list in a reference's or property's fields: references as headed entries.</summary> */
        public static void Array(Painter painter, SerializedProperty list)
        {
            var references = list.arrayElementType.StartsWith("managedReference", StringComparison.Ordinal);
            if (!references) ListView.Draw(painter, list, Label(list));
            else
                ListView.Draw(painter, list, Label(list), Entry,
                    entry => EntryTitles.Part(new AuthoredPart(entry.managedReferenceValue)));
        }

        /** <summary>A headed reference entry's content: its type, then its fields.</summary> */
        public static void Entry(Painter painter, SerializedProperty property)
        {
            var row = painter.Line();
            if (painter.Drawing) Menu(painter, row, property, new GUIContent("Type"), false);
            if (property.managedReferenceValue != null) Body(painter, property);
        }

        /** <summary>A property's name and tooltip.</summary> */
        public static GUIContent Label(SerializedProperty property, string name = null) =>
            new(name ?? property.displayName, property.tooltip);

        #endregion

        #region Helpers

        private static void Leaf(Painter painter, SerializedProperty property, string name, string zero)
        {
            var label = Label(property, name);
            var row = painter.Take(EditorGUI.GetPropertyHeight(property, label, true));
            if (!painter.Drawing) return;
            EditorGUIUtility.labelWidth = painter.LabelWidth(row);
            EditorGUI.PropertyField(row, property, label, true);
            if (!string.IsNullOrEmpty(zero) && IsZero(property)) Note(row, zero);
        }

        private static bool IsZero(SerializedProperty property) =>
            property.propertyType == SerializedPropertyType.Integer && property.intValue == 0
            || property.propertyType == SerializedPropertyType.Float && property.floatValue == 0f;

        private static void Note(Rect row, string text)
        {
            var x = row.x + EditorGUIUtility.labelWidth;
            var style = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleRight };
            var color = GUI.color;
            GUI.color = new Color(color.r, color.g, color.b, 0.6f);
            GUI.Label(new Rect(x, row.y, Mathf.Max(0f, row.xMax - x - 6f), row.height), text, style);
            GUI.color = color;
        }

        private static void Group(Painter painter, SerializedProperty property)
        {
            var row = painter.Line();
            if (painter.Drawing)
                property.isExpanded = EditorGUI.Foldout(row, property.isExpanded, Label(property), true);
            if (!property.isExpanded) return;
            painter.Indent();
            Children(painter, property);
            painter.Outdent();
        }

        private static void Reference(Painter painter, SerializedProperty property, string name)
        {
            var hasBody = HasBody(property);
            var row = painter.Line();
            if (painter.Drawing) Menu(painter, row, property, Label(property, name), hasBody);
            if (!hasBody || !property.isExpanded) return;
            painter.Indent();
            Body(painter, property);
            painter.Outdent();
        }

        private static void Menu(Painter painter, Rect row, SerializedProperty property, GUIContent content,
            bool folds)
        {
            var width = painter.LabelWidth(row);
            var label = new Rect(row.x, row.y, width, row.height);
            var menu = new Rect(label.xMax + 2f, row.y, Mathf.Max(0f, row.width - width - 2f), row.height);
            if (folds) property.isExpanded = EditorGUI.Foldout(label, property.isExpanded, content, true);
            else EditorGUI.LabelField(label, content);
            SubclassMenu.Draw(menu, property, assigned => assigned.isExpanded = true);
        }

        private static bool HasBody(SerializedProperty property)
        {
            var part = new AuthoredPart(property.managedReferenceValue);
            if (!part.IsSet) return false;
            if (part.Capability<IAuthoredReasoner>() != null || part.Capability<IRangedConsideration>() != null)
                return true;
            var child = property.Copy();
            return child.NextVisible(true) && child.depth > property.depth;
        }

        private static void Body(Painter painter, SerializedProperty property)
        {
            var part = new AuthoredPart(property.managedReferenceValue);
            if (part.Capability<IAuthoredReasoner>() != null)
            {
                ReasonerView.Draw(painter, property, false);
                return;
            }

            var conditional = part.Capability<IConditionalConsideration>() != null;
            Children(painter, property, conditional ? FieldNames.Condition : null);
            var ranged = part.Capability<IRangedConsideration>();
            if (ranged != null) PreviewView.Draw(painter, ranged);
        }

        #endregion
    }
}
