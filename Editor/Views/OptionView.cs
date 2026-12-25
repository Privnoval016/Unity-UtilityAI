using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>An option: one line folded; unfolded, when, weight, limits and the rest.</summary> */
    internal static class OptionView
    {
        #region Public API

        /** <summary>Draws one option.</summary> */
        public static void Draw(Painter painter, SerializedProperty option)
        {
            var row = painter.Line();
            if (painter.Drawing)
            {
                var headline = painter.State.Cached(option, "headline",
                    () => OptionText.Headline(AuthoredModel.Of<IAuthoredOption>(option)));
                option.isExpanded = EditorGUI.Foldout(row, option.isExpanded, new GUIContent(headline, headline), true);
            }

            if (!option.isExpanded) return;
            painter.Indent();
            var messages = painter.State.Cached(option, "messages",
                () => ReasonerValidation.ValidateOption(AuthoredModel.Of<IAuthoredOption>(option)));
            foreach (var message in messages) painter.Warning(message.Text);

            FieldView.Named(painter, option, "label");
            FieldView.Named(painter, option, "action");
            When(painter, option);
            Weight(painter, option);
            Limits(painter, option.FindPropertyRelative("limits"));
            Advanced(painter, option);
            painter.Outdent();
        }

        #endregion

        #region Helpers

        private static void When(Painter painter, SerializedProperty option)
        {
            painter.Header("When");
            FieldView.Named(painter, option, "gate");
            FieldView.Named(painter, option, "tier");
            var boosts = option.FindPropertyRelative("tierBoosts");
            ListView.Draw(painter, boosts, FieldView.Label(boosts), FieldView.Children, boost =>
            {
                boost.FindPropertyRelative("condition").managedReferenceValue = null;
                boost.FindPropertyRelative("amount").intValue = 1;
            });
        }

        private static void Weight(Painter painter, SerializedProperty option)
        {
            painter.Header("Weight and considerations");
            FieldView.Named(painter, option, "weight");
            var considerations = option.FindPropertyRelative("considerations");
            ListView.Draw(painter, considerations, FieldView.Label(considerations));
        }

        private static void Limits(Painter painter, SerializedProperty limits)
        {
            painter.Header("Limits");
            FieldView.Named(painter, limits, "perLifetime");
            FieldView.Named(painter, limits, "cooldownCommits");
            FieldView.Named(painter, limits, "cooldownSeconds");
            FieldView.Named(painter, limits, "cooldownFrom");
            FieldView.Named(painter, limits, "mostInARow");
            Ids(painter, limits.FindPropertyRelative("onlyAfter"));
            Ids(painter, limits.FindPropertyRelative("neverAfter"));
        }

        private static void Ids(Painter painter, SerializedProperty ids) =>
            ListView.Draw(painter, ids, FieldView.Label(ids), Id, added => added.stringValue = string.Empty);

        private static void Id(Painter painter, SerializedProperty id)
        {
            var choices = painter.State.Choices;
            if (choices == null)
            {
                FieldView.Draw(painter, id);
                return;
            }

            var row = painter.Line();
            if (!painter.Drawing) return;
            var held = choices.FindIndex(choice => choice.Id == id.stringValue);
            var names = new string[choices.Count];
            for (var i = 0; i < names.Length; i++) names[i] = choices[i].Label;
            EditorGUI.BeginChangeCheck();
            var picked = EditorGUI.Popup(row, held, names);
            if (EditorGUI.EndChangeCheck() && picked >= 0) id.stringValue = choices[picked].Id;
        }

        private static void Advanced(Painter painter, SerializedProperty option)
        {
            var id = option.FindPropertyRelative("id");
            var row = painter.Line();
            if (painter.Drawing) id.isExpanded = EditorGUI.Foldout(row, id.isExpanded, "Advanced", true);
            if (!id.isExpanded) return;

            painter.Indent();
            using (new EditorGUI.DisabledScope(true)) FieldView.Draw(painter, id);
            FieldView.Named(painter, option, "commitTime");
            FieldView.Named(painter, option, "isFallback");
            FieldView.Named(painter, option, "subjects");
            FieldView.Named(painter, option, "subjectWeight");
            FieldView.Named(painter, option, "subjectStep");
            FieldView.Named(painter, option, "child");
            FieldView.Named(painter, option, "childAsset");
            painter.Outdent();
        }

        #endregion
    }
}
