using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>An option: one line folded; unfolded, what it does, when, how much, its limits and the rest.</summary> */
    internal static class OptionView
    {
        private const float NewIdWidth = 60f;

        #region Public API

        /** <summary>Draws one option.</summary> */
        public static void Draw(Painter painter, SerializedProperty option)
        {
            var messages = Messages(painter, option);
            var row = painter.Line();
            if (painter.Drawing)
            {
                var headline = painter.State.Cached(option, "headline",
                    () => OptionText.Headline(AuthoredModel.Of<IAuthoredOption>(option)));
                option.isExpanded = ClippedFoldout.Draw(row, option.isExpanded, headline, atFault: messages.Count > 0);
            }

            if (!option.isExpanded) return;
            painter.Indent();
            var child = option.FindPropertyRelative("child").managedReferenceValue != null;
            var own = child ? messages.FindAll(message => !message.Nested) : messages;
            foreach (var message in own) Problem(painter, option, message);

            FieldView.Named(painter, option, "label");
            Does(painter, option);
            When(painter, option);
            Weight(painter, option);
            Limits(painter, option.FindPropertyRelative("limits"));
            Advanced(painter, option, own);
            painter.Outdent();
        }

        #endregion

        #region Helpers

        private static List<ValidationMessage> Messages(Painter painter, SerializedProperty option)
        {
            var reasoner = painter.State.Reasoner;
            if (reasoner == null)
                return painter.State.Cached(option, "messages",
                    () => ReasonerValidation.ValidateOption(AuthoredModel.Of<IAuthoredOption>(option)));

            var index = PathIndex.Of(option.propertyPath);
            return reasoner.Messages.FindAll(message => message.Option == index);
        }

        private static void Problem(Painter painter, SerializedProperty option, ValidationMessage message)
        {
            painter.Warning(message.ToString());
            if (!message.NeedsId) return;
            var row = painter.Line();
            if (!painter.Drawing) return;
            var button = new Rect(row.xMax - NewIdWidth, row.y, NewIdWidth, row.height);
            if (!GUI.Button(button, "New id", EditorStyles.miniButton)) return;
            ListEditing.NewId(option);
            option.serializedObject.ApplyModifiedProperties();
        }

        private static void Does(Painter painter, SerializedProperty option)
        {
            painter.Header("Does");
            var child = option.FindPropertyRelative("child");
            var asset = option.FindPropertyRelative("childAsset");
            if (child.managedReferenceValue == null && asset.objectReferenceValue == null)
                FieldView.Named(painter, option, "action");
            FieldView.Named(painter, option, "child");
            var model = painter.State.Cached(option, "model", () => AuthoredModel.Of<IAuthoredOption>(option));
            if (asset.objectReferenceValue != null || model == null || Pickable.Asset(model.AuthoredChildAssetType))
                FieldView.Named(painter, option, "childAsset");
        }

        private static void When(Painter painter, SerializedProperty option)
        {
            painter.Header("When");
            FieldView.Named(painter, option, "gate");
            FieldView.Named(painter, option, "tier");
            var boosts = option.FindPropertyRelative("tierBoosts");
            if (painter.Shows(boosts.name))
                ListView.Draw(painter, boosts, painter.Named(boosts),
                (rows, boost) => FieldView.Children(rows, boost, FieldNames.Boost),
                boost => EntryTitles.Boost(
                    new AuthoredPart(boost.FindPropertyRelative("condition").managedReferenceValue),
                    boost.FindPropertyRelative("amount").intValue),
                boost =>
                {
                    boost.FindPropertyRelative("condition").managedReferenceValue = null;
                    boost.FindPropertyRelative("amount").intValue = 1;
                }, folds: false);
            FieldView.Named(painter, option, "isFallback");
        }

        private static void Weight(Painter painter, SerializedProperty option)
        {
            painter.Header("Weight and considerations");
            FieldView.Named(painter, option, "weight");
            var considerations = option.FindPropertyRelative("considerations");
            if (painter.Shows(considerations.name))
                ListView.Draw(painter, considerations, painter.Named(considerations), FieldView.Entry,
                    entry => EntryTitles.Consideration(new AuthoredPart(entry.managedReferenceValue)));
        }

        private static void Limits(Painter painter, SerializedProperty limits)
        {
            painter.Header("Limits");
            FieldView.Named(painter, limits, "perLifetime");
            FieldView.Named(painter, limits, "cooldownCommits");
            FieldView.Named(painter, limits, "cooldownSeconds");
            if (FieldModes.ShowsCooldownFrom(limits.FindPropertyRelative("cooldownCommits").intValue,
                    limits.FindPropertyRelative("cooldownSeconds").floatValue))
                FieldView.Named(painter, limits, "cooldownFrom");
            FieldView.Named(painter, limits, "mostInARow");
            Ids(painter, limits.FindPropertyRelative("onlyAfter"));
            Ids(painter, limits.FindPropertyRelative("neverAfter"));
        }

        private static void Ids(Painter painter, SerializedProperty ids)
        {
            if (painter.Shows(ids.name))
                ListView.Draw(painter, ids, painter.Named(ids), Id, reset: added => added.stringValue = string.Empty);
        }

        private static void Id(Painter painter, SerializedProperty id)
        {
            var choices = painter.State.Reasoner?.Choices;
            if (choices == null)
            {
                FieldView.Draw(painter, id);
                return;
            }

            var row = painter.Line();
            if (!painter.Drawing) return;
            var full = IdChoices.Shown(choices, id.stringValue);
            var style = EditorStyles.popup;
            var shown = TextFit.Trim(full, row.width - style.padding.horizontal,
                part => style.CalcSize(new GUIContent(part)).x - style.padding.horizontal);
            if (!EditorGUI.DropdownButton(row, new GUIContent(shown, full), FocusType.Keyboard, style)) return;

            var menu = new GenericMenu();
            var target = id.Copy();
            foreach (var choice in choices)
            {
                var chosen = choice.Id;
                menu.AddItem(new GUIContent(choice.Label), chosen == id.stringValue, () =>
                {
                    target.serializedObject.Update();
                    target.stringValue = chosen;
                    target.serializedObject.ApplyModifiedProperties();
                });
            }

            menu.DropDown(row);
        }

        private static void Advanced(Painter painter, SerializedProperty option, List<ValidationMessage> messages)
        {
            var subjects = option.FindPropertyRelative("subjects");
            var worth = option.FindPropertyRelative("subjectWeight");
            var step = option.FindPropertyRelative("subjectStep");
            var held = painter.Shows("commitTime") ? option.FindPropertyRelative("commitTime").floatValue : 0f;
            var opens = FieldModes.OpensAdvanced(held, subjects.managedReferenceValue != null,
                worth.managedReferenceValue != null, step.enumValueIndex != 0, messages.Exists(message => message.Advanced));
            var open = painter.State.IsOpen(option, "advanced", opens);

            painter.Space(Painter.SectionGap);
            var row = painter.Line();
            if (painter.Drawing)
            {
                var now = EditorGUI.Foldout(row, open, "Advanced", true);
                if (now != open) painter.State.SetOpen(option, "advanced", now);
            }

            if (!open) return;
            var reasoner = painter.State.Reasoner;
            var takes = reasoner == null || reasoner.SubjectsByAction || subjects.managedReferenceValue != null;

            painter.Indent();
            using (new EditorGUI.DisabledScope(true)) FieldView.Named(painter, option, "id");
            FieldView.Named(painter, option, "commitTime");
            FieldView.Named(painter, option, "subjects");
            if (takes) FieldView.Named(painter, option, "subjectWeight");
            if (reasoner == null || FieldModes.ShowsSubjectStep(reasoner.Order, takes))
                FieldView.Named(painter, option, "subjectStep");
            painter.Outdent();
        }

        #endregion
    }
}
