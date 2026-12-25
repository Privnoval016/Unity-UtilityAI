using System;
using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>A list with add, move, copy and remove buttons.</summary> */
    internal static class ListView
    {
        private const float ArrowWidth = 22f;
        private const float CopyWidth = 40f;
        private const float ButtonsWidth = ArrowWidth * 3f + CopyWidth + 4f;
        private const float AddWidth = 44f;

        #region Public API

        /**
         * <summary>Draws the list. Its change, if a button was pressed, is applied after the last entry.</summary>
         * <param name="entry">Draws one entry; any property when null.</param>
         * <param name="reset">Clears a newly added entry.</param>
         * <param name="copied">Adjusts a copied entry.</param>
         */
        public static void Draw(Painter painter, SerializedProperty list, GUIContent label,
            Action<Painter, SerializedProperty> entry = null, Action<SerializedProperty> reset = null,
            Action<SerializedProperty> copied = null)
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
                var index = i;
                var top = painter.Y;
                painter.Reserve(ButtonsWidth);
                (entry ?? FieldView.Draw)(painter, list.GetArrayElementAtIndex(i));
                if (!painter.Drawing) continue;

                var x = painter.X + painter.Width - ButtonsWidth + 4f;
                if (Button(ref x, top, ArrowWidth, "▲", "Move up")) change = () => ListEditing.Move(list, index, index - 1);
                if (Button(ref x, top, ArrowWidth, "▼", "Move down")) change = () => ListEditing.Move(list, index, index + 1);
                if (Button(ref x, top, CopyWidth, "Copy", "Duplicate")) change = () => ListEditing.Duplicate(list, index, copied);
                if (Button(ref x, top, ArrowWidth, "X", "Remove")) change = () => ListEditing.Remove(list, index);
            }

            painter.Outdent();
            change?.Invoke();
        }

        #endregion

        #region Helpers

        private static bool Button(ref float x, float y, float width, string text, string tooltip)
        {
            var row = new Rect(x, y, width, EditorGUIUtility.singleLineHeight);
            x += width;
            return GUI.Button(row, new GUIContent(text, tooltip), EditorStyles.miniButton);
        }

        #endregion
    }
}
