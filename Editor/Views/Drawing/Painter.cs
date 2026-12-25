using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /**
     * <summary>Lays rows down one under another. The same pass measures (not drawing) and draws, so a height always
     * matches what is drawn.</summary>
     */
    internal sealed class Painter
    {
        public const float SectionGap = 6f;
        private const float Indentation = 14f;

        #region Private Fields

        private readonly float _top;
        private readonly float _column;
        private float _x;
        private float _width;
        private float _y;
        private float _reserved;

        #endregion

        #region Properties

        /** <summary>Whether controls are drawn, not only measured.</summary> */
        public bool Drawing { get; }

        /** <summary>The drawer's kept state.</summary> */
        public ViewState State { get; }

        /** <summary>The height of the rows so far.</summary> */
        public float Height => _y > _top ? _y - _top - EditorGUIUtility.standardVerticalSpacing : 0f;

        /** <summary>Where the next row starts.</summary> */
        public float Y => _y;

        /** <summary>The current row width.</summary> */
        public float Width => _width;

        /** <summary>The current row's left edge.</summary> */
        public float X => _x;

        #endregion

        #region Public API

        /** <summary>A painter over an area; its height is not used.</summary> */
        public Painter(Rect area, bool drawing, ViewState state)
        {
            _x = area.x;
            _width = area.width;
            _y = _top = area.y;
            _column = LabelColumn.At(area.x, area.width);
            Drawing = drawing;
            State = state;
        }

        /** <summary>The next row, narrowed by any reservation, which it uses up.</summary> */
        public Rect Take(float height)
        {
            var row = new Rect(_x, _y, Mathf.Max(0f, _width - _reserved), height);
            _reserved = 0f;
            _y += height + EditorGUIUtility.standardVerticalSpacing;
            return row;
        }

        /** <summary>A single line.</summary> */
        public Rect Line() => Take(EditorGUIUtility.singleLineHeight);

        /** <summary>Keeps space at the right of the next row for buttons.</summary> */
        public void Reserve(float width) => _reserved = width;

        /** <summary>The label width that puts a row's value in this draw's column.</summary> */
        public float LabelWidth(Rect row) => LabelColumn.LabelWidth(_column, row.x, row.width);

        /** <summary>A gap before the next row.</summary> */
        public void Space(float height) => _y += height;

        /** <summary>A bold heading.</summary> */
        public void Header(string text)
        {
            Space(SectionGap);
            var row = Line();
            if (Drawing) EditorGUI.LabelField(row, text, EditorStyles.boldLabel);
        }

        /** <summary>A warning box, as tall as its text.</summary> */
        public void Warning(string text)
        {
            var content = new GUIContent(text);
            var height = Mathf.Max(EditorGUIUtility.singleLineHeight * 2f,
                EditorStyles.helpBox.CalcHeight(content, Mathf.Max(60f, _width - 40f)) + 6f);
            var row = Take(height);
            if (Drawing) EditorGUI.HelpBox(row, text, MessageType.Warning);
        }

        /** <summary>Moves later rows right.</summary> */
        public void Indent()
        {
            _x += Indentation;
            _width -= Indentation;
        }

        /** <summary>Undoes one <see cref="Indent"/>.</summary> */
        public void Outdent()
        {
            _x -= Indentation;
            _width += Indentation;
        }

        #endregion
    }
}
