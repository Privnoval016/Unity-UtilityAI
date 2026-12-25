using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>A reasoner's fields in order, its findings above them.</summary> */
    internal static class ReasonerView
    {
        #region Public API

        /** <summary>Draws a reasoner's fields, with its findings first when asked.</summary> */
        public static void Draw(Painter painter, SerializedProperty reasoner, bool showMessages)
        {
            var model = painter.State.Cached(reasoner, "model", () => AuthoredModel.Of<IAuthoredReasoner>(reasoner));
            var context = painter.State.Cached(reasoner, "context", () => new ReasonerContext(model));
            var options = reasoner.FindPropertyRelative("options");
            if (showMessages && context.Messages.Count > 0) Problems(painter, reasoner, options, context);

            var outer = painter.State.Reasoner;
            painter.State.Reasoner = context;

            ListView.Draw(painter, options, FieldView.Label(options), OptionView.Draw,
                reset: ListEditing.ResetOption, copied: ListEditing.NewId);
            painter.Space(Painter.SectionGap);
            var sources = reasoner.FindPropertyRelative("sources");
            ListView.Draw(painter, sources, FieldView.Label(sources), FieldView.Entry,
                entry => EntryTitles.Part(new AuthoredPart(entry.managedReferenceValue)));
            Selection(painter, reasoner.FindPropertyRelative("selection"));
            FieldView.Named(painter, reasoner, "order");
            if (FieldModes.ShowsSubjectWeight(context.Order, ReasonerValidation.HasSubjects(model)))
                FieldView.Named(painter, reasoner, "subjectWeight");
            Advanced(painter, reasoner, context);

            painter.State.Reasoner = outer;
        }

        #endregion

        #region Helpers

        private static void Problems(Painter painter, SerializedProperty reasoner, SerializedProperty options,
            ReasonerContext context)
        {
            var open = painter.State.IsOpen(reasoner, "problems", true);
            var row = painter.Line();
            if (painter.Drawing)
            {
                var now = ClippedFoldout.Draw(row, open, ProblemText.Summary(context.Messages.Count), true, true);
                if (now != open) painter.State.SetOpen(reasoner, "problems", now);
            }

            if (!open) return;
            painter.Indent();
            foreach (var message in context.Messages)
            {
                if (message.Option < 0)
                {
                    painter.Warning(message.ToString());
                    continue;
                }

                var line = painter.Line();
                if (!painter.Drawing) continue;
                if (GUI.Button(line, GUIContent.none, GUIStyle.none) && message.Option < options.arraySize)
                    options.GetArrayElementAtIndex(message.Option).isExpanded = true;
                EditorGUIUtility.AddCursorRect(line, MouseCursor.Link);
                ClippedFoldout.Text(line, message.ToString());
            }

            painter.Outdent();
            painter.Space(Painter.SectionGap);
        }

        private static void Selection(Painter painter, SerializedProperty selection)
        {
            painter.Header("Selection");
            var within = selection.FindPropertyRelative("withinTier");
            FieldView.Draw(painter, within);
            var mode = (WithinTier)within.enumValueIndex;
            if (FieldModes.ShowsBestShare(mode)) FieldView.Named(painter, selection, "bestShare");
            if (FieldModes.ShowsTopN(mode)) FieldView.Named(painter, selection, "topN");
            FieldView.Named(painter, selection, "inertia");
        }

        private static void Advanced(Painter painter, SerializedProperty reasoner, ReasonerContext context)
        {
            var open = painter.State.IsOpen(reasoner, "advanced", context.SubjectsByAction);
            painter.Space(Painter.SectionGap);
            var row = painter.Line();
            if (painter.Drawing)
            {
                var now = EditorGUI.Foldout(row, open, "Advanced", true);
                if (now != open) painter.State.SetOpen(reasoner, "advanced", now);
            }

            if (!open) return;
            painter.Indent();
            FieldView.Named(painter, reasoner, "actionSubjects");
            painter.Outdent();
        }

        #endregion
    }
}
