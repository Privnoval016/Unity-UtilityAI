using System;
using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /**
     * <summary>Lays rows down one under another. The same pass measures (not drawing) and draws, so a height always
     * matches what is drawn.</summary>
     */
    public sealed class Painter
    {
        /** <summary>The gap that sets a section apart.</summary> */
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

        /** <summary>A painter over an area; its height is not used. No state given: a fresh one.</summary> */
        public Painter(Rect area, bool drawing, ViewState state = null)
        {
            _x = area.x;
            _width = area.width;
            _y = _top = area.y;
            _column = LabelColumn.At(area.x, area.width);
            Drawing = drawing;
            State = state ?? new ViewState();
        }

        /**
         * <summary>Paints rows inside an immediate-mode layout, as an inspector does: once to measure, once to draw into
         * the space reserved. Keep the state between calls.</summary>
         */
        public static void Layout(ViewState state, Action<Painter> paint)
        {
            var width = state.Width > 0f ? state.Width : EditorGUIUtility.currentViewWidth - 30f;
            var measure = new Painter(new Rect(0f, 0f, width, 0f), false, state);
            paint(measure);
            var area = GUILayoutUtility.GetRect(0f, measure.Height, GUILayout.ExpandWidth(true));
            if (Event.current.type == EventType.Repaint) state.Width = area.width;

            var labels = EditorGUIUtility.labelWidth;
            paint(new Painter(area, true, state));
            EditorGUIUtility.labelWidth = labels;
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

        /** <summary>Text wrapped to the row's width.</summary> */
        public void Text(string text, GUIStyle style)
        {
            var content = new GUIContent(text);
            var row = Take(style.CalcHeight(content, _width));
            if (Drawing) GUI.Label(row, content, style);
        }

        /** <summary>A property as Unity or its own drawer draws it, its value in this draw's column.</summary> */
        public void Native(SerializedProperty property, GUIContent label = null)
        {
            label ??= FieldView.Label(property);
            var row = Take(EditorGUI.GetPropertyHeight(property, label, true));
            if (!Drawing) return;
            EditorGUIUtility.labelWidth = LabelWidth(row);
            EditorGUI.PropertyField(row, property, label, true);
        }

        /**
         * <summary>A property as this package draws it: a reference gets its fold, type menu and fields, and is left out
         * when there is no type to pick.</summary>
         */
        public void Field(SerializedProperty property, string name = null, ReasonerForm form = null)
        {
            var outer = State.Form;
            State.Form = form ?? outer;
            FieldView.Draw(this, property, name, null);
            State.Form = outer;
        }

        /**
         * <summary>Only a reference's row, its fold and type menu, for a host that draws the fields itself. Returns
         * whether there is a value and it is unfolded.</summary>
         */
        public bool Reference(SerializedProperty property, GUIContent label = null) =>
            FieldView.Row(this, property, label ?? FieldView.Label(property));

        /** <summary>A reasoner's fields, its findings above them, under the host's form.</summary> */
        public void Reasoner(SerializedProperty reasoner, ReasonerForm form = null, bool findings = true)
        {
            var outer = State.Form;
            State.Form = form ?? outer;
            ReasonerView.Draw(this, reasoner, findings);
            State.Form = outer;
        }

        /** <summary>Whether the host's form draws a field.</summary> */
        internal bool Shows(string field) => State.Form?.Shows(field) != false;

        /** <summary>The name shown for a field: the host's, the drawers', else its own.</summary> */
        internal GUIContent Named(SerializedProperty property) =>
            FieldView.Label(property, State.Form != null ? State.Form.NameOf(property.name) : FieldNames.Option(property.name));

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
