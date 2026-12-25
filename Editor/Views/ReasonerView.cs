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
            if (showMessages)
            {
                var messages = painter.State.Cached(reasoner, "messages", () => ReasonerValidation.Validate(model));
                foreach (var message in messages) painter.Warning(message.ToString());
            }

            var outer = painter.State.Choices;
            painter.State.Choices = painter.State.Cached(reasoner, "choices", () => IdChoices.For(model));

            var options = reasoner.FindPropertyRelative("options");
            ListView.Draw(painter, options, FieldView.Label(options), OptionView.Draw, ListEditing.ResetOption,
                ListEditing.NewId);
            var sources = reasoner.FindPropertyRelative("sources");
            ListView.Draw(painter, sources, FieldView.Label(sources));
            painter.Header("Selection");
            FieldView.Children(painter, reasoner.FindPropertyRelative("selection"));
            FieldView.Named(painter, reasoner, "order");
            FieldView.Named(painter, reasoner, "subjectWeight");
            Advanced(painter, reasoner);

            painter.State.Choices = outer;
        }

        #endregion

        #region Helpers

        private static void Advanced(Painter painter, SerializedProperty reasoner)
        {
            var fold = reasoner.FindPropertyRelative("order");
            var row = painter.Line();
            if (painter.Drawing) fold.isExpanded = EditorGUI.Foldout(row, fold.isExpanded, "Advanced", true);
            if (!fold.isExpanded) return;
            painter.Indent();
            FieldView.Named(painter, reasoner, "actionSubjects");
            painter.Outdent();
        }

        #endregion
    }
}
