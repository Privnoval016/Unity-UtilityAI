namespace UtilityAI.EditorTools
{
    /** <summary>A record folded to one sentence.</summary> */
    public static class RecordHeadline
    {
        #region Public API

        /** <summary>What was chosen, at what odds, among how many, in which tier.</summary> */
        public static string Of(DecisionRecord record)
        {
            switch (record.Kind)
            {
                case DecisionKind.Nothing:
                    return "Chose nothing: no option was usable";
                case DecisionKind.External:
                    var label = string.IsNullOrEmpty(record.ChosenLabel) ? "nothing" : record.ChosenLabel;
                    var outside = "Outside the reasoner: " + label;
                    return string.IsNullOrEmpty(record.Reason) ? outside : outside + " (" + record.Reason + ")";
            }

            var name = RecordWords.Name(record.ChosenLabel, record.ChosenSubjectLabel);
            if (record.Kind == DecisionKind.Fallback) return "Nothing else was usable, fell back to " + name;

            var chosen = ChosenIndex(record);
            if (chosen < 0) return "Chose " + name;
            var candidate = record.Candidates[chosen];
            return "Chose " + name + ", " + RecordWords.Percent(candidate.Odds) + " of " + Rivals(record, chosen)
                   + " in tier " + candidate.Tier + (candidate.Held ? ", held" : string.Empty);
        }

        /** <summary>The candidate that won, or -1.</summary> */
        public static int ChosenIndex(DecisionRecord record)
        {
            if (record.Kind != DecisionKind.Chosen && record.Kind != DecisionKind.Fallback) return -1;
            var found = -1;
            for (var i = 0; i < record.Candidates.Count; i++)
            {
                var candidate = record.Candidates[i];
                if (candidate.OptionId != record.ChosenId || candidate.SubjectLabel != record.ChosenSubjectLabel) continue;
                if (candidate.Odds > 0f) return i;
                if (found < 0) found = i;
            }

            return found;
        }

        #endregion

        #region Helpers

        private static int Rivals(DecisionRecord record, int index)
        {
            var candidates = record.Candidates;
            var depth = candidates[index].Depth;
            var first = index;
            while (first > 0 && candidates[first - 1].Depth >= depth) first--;
            var count = 0;
            for (var i = first; i < candidates.Count && candidates[i].Depth >= depth; i++)
                if (candidates[i].Depth == depth && candidates[i].Odds > 0f)
                    count++;
            return count;
        }

        #endregion
    }
}
