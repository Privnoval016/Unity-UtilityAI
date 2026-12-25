using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>A foldout whose text stays inside its row, trimmed with an ellipsis, the whole of it in the tooltip.</summary> */
    internal static class ClippedFoldout
    {
        private const float ArrowWidth = 14f;
        private const float IconWidth = 18f;

        #region Public API

        public static bool Draw(Rect row, bool open, string text, bool bold = false, bool atFault = false)
        {
            var now = EditorGUI.Foldout(row, open, GUIContent.none, true);
            var offset = EditorGUIUtility.hierarchyMode ? 0f : ArrowWidth;
            var label = new Rect(row.x + offset, row.y, Mathf.Max(0f, row.width - offset), row.height);
            if (atFault)
            {
                GUI.Label(new Rect(label.x, label.y, IconWidth, label.height), Icons.Warning);
                label.xMin += IconWidth;
            }

            Text(label, text, bold);
            return now;
        }

        /** <summary>A row with nothing to open, its text where a foldout's would be.</summary> */
        public static void Leaf(Rect row, string text, bool bold = false)
        {
            var offset = EditorGUIUtility.hierarchyMode ? 0f : ArrowWidth;
            Text(new Rect(row.x + offset, row.y, Mathf.Max(0f, row.width - offset), row.height), text, bold);
        }

        /** <summary>One line of text, trimmed to its place.</summary> */
        public static void Text(Rect place, string text, bool bold = false, GUIStyle basis = null)
        {
            var style = new GUIStyle(basis ?? EditorStyles.label) { clipping = TextClipping.Clip, wordWrap = false };
            if (bold) style.fontStyle = FontStyle.Bold;
            var shown = TextFit.Trim(text, place.width, part => style.CalcSize(new GUIContent(part)).x);
            GUI.Label(place, new GUIContent(shown, text), style);
        }

        #endregion
    }
}
