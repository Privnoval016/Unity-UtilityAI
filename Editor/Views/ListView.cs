using System;
using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>A list with add, move, duplicate and remove buttons.</summary> */
    internal static class ListView
    {
        private const float ButtonWidth = 22f;
        private const float ButtonsWidth = ButtonWidth * 4f + 4f;
        private const float AddWidth = 44f;
        private const float EntryGap = 3f;

        #region Public API

        /**
         * <summary>Draws the list. Its change, if a button was pressed, is applied after the last entry.</summary>
         * <param name="body">Draws one entry; any property when null.</param>
         * <param name="title">Heads each entry, the buttons on its heading; null puts them beside the entry's first
         * row.</param>
         * <param name="reset">Clears a newly added entry.</param>
         * <param name="copied">Adjusts a copied entry.</param>
         * <param name="folds">Whether a headed entry folds.</param>
         */
        public static void Draw(Painter painter, SerializedProperty list, GUIContent label,
            Action<Painter, SerializedProperty> body = null, Func<SerializedProperty, string> title = null,
            Action<SerializedProperty> reset = null, Action<SerializedProperty> copied = null, bool folds = true)
        {
            Action change = null;
            var header = painter.Line();
            if (painter.Drawing)
            {
                var text = new Rect(header.x, header.y, header.width - AddWidth, header.height);
                EditorGUI.LabelField(text, new GUIContent($"{label.text} ({list.arraySize})", label.tooltip));
                if (GUI.Button(new Rect(text.xMax, header.y, AddWidth, header.height), "Add", EditorStyles.miniButton))
                    change = () => ListEditing.Add(list, reset);
            }

            painter.Indent();
            for (var i = 0; i < list.arraySize; i++)
            {
                var entry = list.GetArrayElementAtIndex(i);
                var top = painter.Y;
                if (title != null) Headed(painter, entry, body ?? FieldView.Draw, title, folds);
                else
                {
                    painter.Reserve(ButtonsWidth);
                    (body ?? FieldView.Draw)(painter, entry);
                }

                if (!painter.Drawing) continue;
                var pressed = Buttons(painter, list, i, top, copied);
                if (pressed != null) change = pressed;
            }

            painter.Outdent();
            change?.Invoke();
        }

        #endregion

        #region Helpers

        private static void Headed(Painter painter, SerializedProperty entry,
            Action<Painter, SerializedProperty> body, Func<SerializedProperty, string> title, bool folds)
        {
            var empty = entry.propertyType == SerializedPropertyType.ManagedReference
                        && entry.managedReferenceValue == null;
            folds &= !empty;

            painter.Reserve(ButtonsWidth);
            var head = painter.Line();
            if (painter.Drawing)
            {
                var full = new Rect(head.x, head.y, head.width + ButtonsWidth, head.height);
                EditorGUI.DrawRect(full, new Color(0.5f, 0.5f, 0.5f, 0.12f));
                if (folds) entry.isExpanded = ClippedFoldout.Draw(head, entry.isExpanded, title(entry), true);
                else ClippedFoldout.Text(head, title(entry), true);
            }

            if (!folds || entry.isExpanded)
            {
                painter.Indent();
                body(painter, entry);
                painter.Outdent();
                if (painter.Drawing)
                    EditorGUI.DrawRect(new Rect(head.x + 2f, head.yMax, 2f, Mathf.Max(0f, painter.Y - head.yMax - 2f)),
                        new Color(0.5f, 0.5f, 0.5f, 0.3f));
            }

            painter.Space(EntryGap);
        }

        private static Action Buttons(Painter painter, SerializedProperty list, int index, float y,
            Action<SerializedProperty> copied)
        {
            Action pressed = null;
            var x = painter.X + painter.Width - ButtonsWidth + 4f;
            using (new EditorGUI.DisabledScope(index == 0))
                if (Button(ref x, y, new GUIContent("▲", "Move up")))
                    pressed = () => ListEditing.Move(list, index, index - 1);
            using (new EditorGUI.DisabledScope(index == list.arraySize - 1))
                if (Button(ref x, y, new GUIContent("▼", "Move down")))
                    pressed = () => ListEditing.Move(list, index, index + 1);
            if (Button(ref x, y, Icons.Duplicate)) pressed = () => ListEditing.Duplicate(list, index, copied);
            if (Button(ref x, y, new GUIContent("X", "Remove"))) pressed = () => ListEditing.Remove(list, index);
            return pressed;
        }

        private static bool Button(ref float x, float y, GUIContent content)
        {
            var row = new Rect(x, y, ButtonWidth, EditorGUIUtility.singleLineHeight);
            x += ButtonWidth;
            return GUI.Button(row, content, EditorStyles.miniButton);
        }

        #endregion
    }
}
