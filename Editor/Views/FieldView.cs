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
        public static void Draw(Painter painter, SerializedProperty property)
        {
            if (property.propertyType == SerializedPropertyType.ManagedReference) Reference(painter, property);
            else if (property.isArray && property.propertyType != SerializedPropertyType.String)
                ListView.Draw(painter, property, Label(property));
            else if (property.propertyType == SerializedPropertyType.Generic && property.hasVisibleChildren)
                Group(painter, property);
            else Leaf(painter, property);
        }

        /** <summary>Draws a child of a property by name.</summary> */
        public static void Named(Painter painter, SerializedProperty parent, string name) =>
            Draw(painter, parent.FindPropertyRelative(name));

        /** <summary>Draws each visible child.</summary> */
        public static void Children(Painter painter, SerializedProperty property)
        {
            var child = property.Copy();
            var end = property.GetEndProperty();
            if (!child.NextVisible(true)) return;
            while (!SerializedProperty.EqualContents(child, end))
            {
                Draw(painter, child.Copy());
                if (!child.NextVisible(false)) return;
            }
        }

        /** <summary>A property's name and tooltip.</summary> */
        public static GUIContent Label(SerializedProperty property) => new(property.displayName, property.tooltip);

        /** <summary>Sizes the label column to a row width.</summary> */
        public static void FitLabels(float width) =>
            EditorGUIUtility.labelWidth = Mathf.Clamp(width * 0.4f, 70f, 220f);

        #endregion

        #region Helpers

        private static void Leaf(Painter painter, SerializedProperty property)
        {
            var label = Label(property);
            var row = painter.Take(EditorGUI.GetPropertyHeight(property, label, true));
            if (!painter.Drawing) return;
            FitLabels(row.width);
            EditorGUI.PropertyField(row, property, label, true);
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

        private static void Reference(Painter painter, SerializedProperty property)
        {
            var value = property.managedReferenceValue;
            var row = painter.Line();
            if (painter.Drawing)
            {
                FitLabels(row.width);
                var label = new Rect(row.x, row.y, EditorGUIUtility.labelWidth, row.height);
                var menu = new Rect(label.xMax, row.y, Mathf.Max(0f, row.width - label.width), row.height);
                if (value == null) EditorGUI.LabelField(label, Label(property));
                else property.isExpanded = EditorGUI.Foldout(label, property.isExpanded, Label(property), true);
                SubclassMenu.Draw(menu, property, assigned => assigned.isExpanded = true);
            }

            if (value == null || !property.isExpanded) return;
            painter.Indent();
            var part = new AuthoredPart(value);
            if (part.Capability<IAuthoredReasoner>() != null) ReasonerView.Draw(painter, property, false);
            else
            {
                Children(painter, property);
                var ranged = part.Capability<IRangedConsideration>();
                if (ranged != null) PreviewView.Draw(painter, ranged);
            }

            painter.Outdent();
        }

        #endregion
    }
}
