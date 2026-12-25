using System.Collections.Generic;
using System.Text;

namespace UtilityAI.EditorTools
{
    /** <summary>Records as plain text, for copying out of the window.</summary> */
    public static class RecordText
    {
        #region Public API

        /** <summary>An agent's records, newest first.</summary> */
        public static string Of(string agent, IReadOnlyList<DecisionRecord> records, string description = null)
        {
            var text = new StringBuilder().Append(agent).Append('\n');
            if (!string.IsNullOrEmpty(description)) text.Append(description).Append('\n');
            for (var i = 0; i < records.Count; i++) Append(text, records[i]);
            return text.ToString();
        }

        /** <summary>One record with its candidates, tables and rolls.</summary> */
        public static string Of(DecisionRecord record)
        {
            var text = new StringBuilder();
            Append(text, record);
            return text.ToString();
        }

        /** <summary>The newest record that is a reasoner's own decision (not an outside choice), which the window opens; -1 for none.</summary> */
        public static int NewestDecision(IReadOnlyList<DecisionRecord> records)
        {
            for (var i = 0; i < records.Count; i++)
                if (records[i].Kind != DecisionKind.External)
                    return i;
            return -1;
        }

        #endregion

        #region Helpers

        private static void Append(StringBuilder text, DecisionRecord record)
        {
            text.Append('#').Append(record.Number).Append(' ').Append(RecordHeadline.Of(record)).Append('\n');
            foreach (var row in CandidateRows.Of(record))
            {
                text.Append(' ', row.Depth * 2).Append(row.Chosen ? "* " : "- ").Append(row.Name)
                    .Append(", tier ").Append(row.Tier).Append(", weight ").Append(row.Weight)
                    .Append(", ").Append(row.Odds);
                if (row.Reason.Length > 0) text.Append(", ").Append(row.Reason);
                text.Append('\n');
                foreach (var line in row.Details) text.Append(' ', row.Depth * 2 + 4).Append(line).Append('\n');
            }

            Section(text, "Subjects", RecordTables.Subjects(record));
            Section(text, "Steps", RecordTables.Steps(record));
            foreach (var draw in record.Draws)
                text.Append("  Roll ").Append(RecordWords.Number(draw.Value))
                    .Append(draw.Purpose == DrawPurpose.Option ? " for an option" : " for a subject").Append('\n');
        }

        private static void Section(StringBuilder text, string title, List<string> lines)
        {
            if (lines.Count == 0) return;
            text.Append("  ").Append(title).Append('\n');
            foreach (var line in lines) text.Append("    ").Append(line).Append('\n');
        }

        #endregion
    }
}
