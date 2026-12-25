using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>One record: its headline, and unfolded its candidates, tables and copy button.</summary> */
    internal sealed class RecordView
    {
        private const float Indentation = 14f;
        private const float TierWidth = 34f;
        private const float WeightWidth = 48f;
        private const float OddsWidth = 40f;
        private const float WideFrom = 460f;

        #region Private Fields

        private readonly HashSet<(DecisionRecord, int)> _open = new();
        private readonly Dictionary<DecisionRecord, (string, List<CandidateRow>)> _made = new();
        private readonly Action<Action> _later;

        #endregion

        #region Properties

        /** <summary>Candidate rows drawn since the count was last cleared.</summary> */
        public int Rows { get; set; }

        #endregion

        #region Public API

        /** <summary>A view that hands its state changes to be made before the next layout.</summary> */
        public RecordView(Action<Action> later) => _later = later;

        /** <summary>Unfolds or folds a record.</summary> */
        public void SetOpen(DecisionRecord record, bool open) => Set((record, -1), open);

        /** <summary>Forgets what was made for records no longer shown.</summary> */
        public void Forget() => _made.Clear();

        /** <summary>Draws the record at the given width.</summary> */
        public void Draw(DecisionRecord record, float width)
        {
            var (headline, rows) = Made(record);
            var key = (record, -1);
            Fold(key, Line(0f), new GUIContent($"#{record.Number}  {headline}", headline), EditorStyles.foldout);
            if (!_open.Contains(key)) return;

            var wide = width >= WideFrom;
            if (rows.Count > 0) Heading(Line(Indentation), wide);
            foreach (var row in rows) Candidate(record, row, wide);
            Table("Subjects", RecordTables.Subjects(record));
            Table("Steps", RecordTables.Steps(record));
            var button = Line(Indentation);
            button.width = 90f;
            if (GUI.Button(button, "Copy record", EditorStyles.miniButton))
                EditorGUIUtility.systemCopyBuffer = RecordText.Of(record);
        }

        #endregion

        #region Helpers

        private (string, List<CandidateRow>) Made(DecisionRecord record)
        {
            if (_made.TryGetValue(record, out var made)) return made;
            made = (RecordHeadline.Of(record), CandidateRows.Of(record));
            _made[record] = made;
            return made;
        }

        private static Rect Line(float indent)
        {
            var row = GUILayoutUtility.GetRect(0f, EditorGUIUtility.singleLineHeight, GUILayout.ExpandWidth(true));
            row.x += indent;
            row.width = Mathf.Max(0f, row.width - indent);
            return row;
        }

        private void Set((DecisionRecord, int) key, bool open)
        {
            if (open) _open.Add(key);
            else _open.Remove(key);
        }

        private void Fold((DecisionRecord, int) key, Rect row, GUIContent content, GUIStyle style)
        {
            var was = _open.Contains(key);
            var now = EditorGUI.Foldout(row, was, content, true, style);
            if (now != was) _later(() => Set(key, now));
        }

        private static void Columns(Rect row, bool wide, out Rect name, out Rect tier, out Rect weight, out Rect odds,
            out Rect reason)
        {
            var fixedWidth = TierWidth + WeightWidth + OddsWidth;
            var rest = Mathf.Max(0f, row.width - fixedWidth);
            var nameWidth = wide ? rest * 0.55f : rest;
            name = new Rect(row.x, row.y, nameWidth, row.height);
            tier = new Rect(name.xMax, row.y, TierWidth, row.height);
            weight = new Rect(tier.xMax, row.y, WeightWidth, row.height);
            odds = new Rect(weight.xMax, row.y, OddsWidth, row.height);
            reason = new Rect(odds.xMax + 6f, row.y, Mathf.Max(0f, row.xMax - odds.xMax - 6f), row.height);
        }

        private static void Heading(Rect row, bool wide)
        {
            Columns(row, wide, out var name, out var tier, out var weight, out var odds, out var reason);
            GUI.Label(name, "Candidate", EditorStyles.miniBoldLabel);
            GUI.Label(tier, "Tier", EditorStyles.miniBoldLabel);
            GUI.Label(weight, "Weight", EditorStyles.miniBoldLabel);
            GUI.Label(odds, "Odds", EditorStyles.miniBoldLabel);
            if (wide) GUI.Label(reason, "Reason", EditorStyles.miniBoldLabel);
        }

        private void Candidate(DecisionRecord record, CandidateRow row, bool wide)
        {
            Rows++;
            var indent = Indentation * row.Depth;
            var line = Line(Indentation);
            Columns(line, wide, out var name, out var tier, out var weight, out var odds, out var reason);
            name.x += indent - Indentation;
            name.width = Mathf.Max(0f, name.width - (indent - Indentation));

            var key = (record, row.Index);
            var style = new GUIStyle(EditorStyles.foldout);
            if (row.Chosen) style.fontStyle = FontStyle.Bold;
            Fold(key, name, new GUIContent(row.Name, row.Name), style);
            GUI.Label(tier, row.Tier);
            GUI.Label(weight, row.Weight);
            GUI.Label(odds, row.Odds);
            if (row.Reason.Length > 0)
            {
                if (!wide) reason = Line(indent + Indentation);
                GUI.Label(reason, new GUIContent(row.Reason, row.Reason), EditorStyles.miniLabel);
            }

            if (!_open.Contains(key)) return;
            foreach (var detail in row.Details)
                GUI.Label(Line(indent + Indentation * 2f), new GUIContent(detail, detail), EditorStyles.miniLabel);
        }

        private static void Table(string title, List<string> lines)
        {
            if (lines.Count == 0) return;
            GUI.Label(Line(Indentation), title, EditorStyles.miniBoldLabel);
            foreach (var line in lines) GUI.Label(Line(Indentation * 2f), line, EditorStyles.miniLabel);
        }

        #endregion
    }
}
