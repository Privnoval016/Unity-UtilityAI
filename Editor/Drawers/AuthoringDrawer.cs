using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /**
     * <summary>A property drawer whose height and drawing come from one pass: override <see cref="Paint"/> and lay rows
     * on the painter.</summary>
     */
    public abstract class AuthoringDrawer : PropertyDrawer
    {
        #region Private Fields

        private readonly ViewState _state = new();

        #endregion

        #region Properties

        /** <summary>The height of the rows last drawn.</summary> */
        public float DrawnHeight { get; private set; }

        #endregion

        #region Public API

        /** <inheritdoc /> */
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var width = _state.Width > 0f ? _state.Width : EditorGUIUtility.currentViewWidth - 40f;
            var painter = new Painter(new Rect(0f, 0f, width, 0f), false, _state);
            Paint(painter, property);
            return painter.Height;
        }

        /** <inheritdoc /> */
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var area = EditorGUI.IndentedRect(position);
            var indent = EditorGUI.indentLevel;
            var labels = EditorGUIUtility.labelWidth;
            EditorGUI.indentLevel = 0;
            if (Event.current.type == EventType.Repaint) _state.Width = area.width;

            var painter = new Painter(area, true, _state);
            Paint(painter, property);
            DrawnHeight = painter.Height;

            EditorGUI.indentLevel = indent;
            EditorGUIUtility.labelWidth = labels;
        }

        #endregion

        #region Helpers

        /** <summary>Lays the property's rows; run to measure and to draw.</summary> */
        protected abstract void Paint(Painter painter, SerializedProperty property);

        #endregion
    }
}
