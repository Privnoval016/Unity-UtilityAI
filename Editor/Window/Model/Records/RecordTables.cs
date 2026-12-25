using System.Collections.Generic;

namespace UtilityAI.EditorTools
{
    /** <summary>The subject table and the steps, for records where subjects were not simply picked last.</summary> */
    public static class RecordTables
    {
        #region Public API

        /** <summary>One line for each subject and its odds; empty when no table was made.</summary> */
        public static List<string> Subjects(DecisionRecord record)
        {
            var lines = new List<string>(record.Subjects.Count);
            foreach (var subject in record.Subjects)
                lines.Add(Indent(subject.Depth) + subject.Label + ": worth " + RecordWords.Number(subject.Worth) + ", "
                          + RecordWords.Percent(subject.Odds));
            return lines;
        }

        /** <summary>The choices in order; empty when every one followed Option First.</summary> */
        public static List<string> Steps(DecisionRecord record)
        {
            var lines = new List<string>();
            if (record.Steps.TrueForAll(step => step.Order == ChoiceOrder.OptionFirst)) return lines;
            foreach (var step in record.Steps)
                lines.Add(Indent(step.Depth) + (step.Purpose == DrawPurpose.Option ? "Option: " : "Subject: ")
                          + step.Picked);
            return lines;
        }

        #endregion

        #region Helpers

        private static string Indent(int depth) => new(' ', depth > 1 ? (depth - 1) * 2 : 0);

        #endregion
    }
}
