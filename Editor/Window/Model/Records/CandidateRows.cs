using System.Collections.Generic;

namespace UtilityAI.EditorTools
{
    /** <summary>A record's candidates in reading order: by tier then odds, each one's nested choices under it.</summary> */
    public static class CandidateRows
    {
        #region Public API

        /** <summary>The rows of a record.</summary> */
        public static List<CandidateRow> Of(DecisionRecord record)
        {
            var rows = new List<CandidateRow>(record.Candidates.Count);
            Add(record, 0, record.Candidates.Count, RecordHeadline.ChosenIndex(record), rows);
            return rows;
        }

        #endregion

        #region Helpers

        private static void Add(DecisionRecord record, int from, int to, int chosen, List<CandidateRow> rows)
        {
            var candidates = record.Candidates;
            var siblings = new List<int>();
            var top = int.MinValue;
            for (var i = from; i < to; i++)
            {
                if (candidates[i].Depth != candidates[from].Depth) continue;
                siblings.Add(i);
                if (candidates[i].Odds > 0f && candidates[i].Tier > top) top = candidates[i].Tier;
            }

            var order = new List<int>(siblings);
            order.Sort((left, right) => Compare(candidates, left, right));
            foreach (var index in order)
            {
                rows.Add(new CandidateRow(index, candidates[index], Reason(candidates[index], top), index == chosen));
                var end = index + 1;
                while (end < to && candidates[end].Depth > candidates[index].Depth) end++;
                if (end > index + 1) Add(record, index + 1, end, chosen, rows);
            }
        }

        private static int Compare(IReadOnlyList<CandidateRecord> candidates, int left, int right)
        {
            var byTier = candidates[right].Tier.CompareTo(candidates[left].Tier);
            if (byTier != 0) return byTier;
            var byOdds = candidates[right].Odds.CompareTo(candidates[left].Odds);
            return byOdds != 0 ? byOdds : left.CompareTo(right);
        }

        private static string Reason(CandidateRecord candidate, int top)
        {
            if (candidate.Drop != DropReason.None) return Dropped(candidate);
            if (candidate.Odds > 0f) return string.Empty;
            if (candidate.IsFallback) return "Fallback, not needed";
            return candidate.Tier < top ? "Lower tier" : "Left out of the roll";
        }

        private static string Dropped(CandidateRecord candidate)
        {
            if (candidate.Drop != DropReason.GateFalse) return candidate.DropDetail;
            var gate = OptionText.Summary(candidate.Gate);
            return gate.Length == 0 ? candidate.DropDetail : candidate.DropDetail + ": " + gate;
        }

        #endregion
    }
}
