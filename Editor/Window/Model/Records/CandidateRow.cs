using System.Collections.Generic;

namespace UtilityAI.EditorTools
{
    /** <summary>One candidate as the window lists it.</summary> */
    public sealed class CandidateRow
    {
        #region Properties

        /** <summary>Its place in the record, the same across sorting.</summary> */
        public int Index { get; }

        /** <summary>The nesting level, 1 the top.</summary> */
        public int Depth { get; }

        /** <summary>Option and subject.</summary> */
        public string Name { get; }

        /** <summary>The tier it was judged in.</summary> */
        public string Tier { get; }

        /** <summary>The final weight.</summary> */
        public string Weight { get; }

        /** <summary>Its chance in its reasoner's roll.</summary> */
        public string Odds { get; }

        /** <summary>Why it could not win; empty when it could.</summary> */
        public string Reason { get; }

        /** <summary>Whether it won.</summary> */
        public bool Chosen { get; }

        /** <summary>The lines shown when the row is unfolded.</summary> */
        public IReadOnlyList<string> Details { get; }

        /** <summary>Whether unfolding tells more than the columns do.</summary> */
        public bool Expandable { get; }

        #endregion

        #region Public API

        /** <summary>A row.</summary> */
        public CandidateRow(int index, CandidateRecord candidate, string reason, bool chosen)
        {
            Index = index;
            Depth = candidate.Depth;
            Name = RecordWords.Name(candidate.Label, candidate.SubjectLabel);
            Tier = candidate.Tier.ToString();
            Weight = RecordWords.Number(candidate.FinalWeight);
            Odds = RecordWords.Percent(candidate.Odds);
            Reason = reason;
            Chosen = chosen;
            Details = CandidateDetails.Of(candidate);
            Expandable = candidate.Factors.Count > 0 || candidate.Modifiers.Count > 0 || candidate.TierBoost != 0
                         || candidate.Inertia != 1f;
        }

        #endregion
    }
}
