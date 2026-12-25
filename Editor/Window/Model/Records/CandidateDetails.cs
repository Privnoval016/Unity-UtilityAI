using System.Collections.Generic;
using System.Text;

namespace UtilityAI.EditorTools
{
    /** <summary>How a candidate's tier and weight came about.</summary> */
    public static class CandidateDetails
    {
        #region Public API

        /** <summary>Tier, weight, each factor and each modifier, a line each.</summary> */
        public static List<string> Of(CandidateRecord candidate)
        {
            var lines = new List<string>
            {
                $"Tier {candidate.Tier}: base {candidate.BaseTier}, boosts {RecordWords.Signed(candidate.TierBoost)}",
                $"Weight {RecordWords.Number(candidate.FinalWeight)}: base {RecordWords.Number(candidate.BaseWeight)}, "
                + $"factors {RecordWords.Number(candidate.Factor)}, inertia {RecordWords.Number(candidate.Inertia)}"
            };
            for (var i = 0; i < candidate.Factors.Count; i++)
            {
                var label = candidate.Factors[i].Label;
                var name = string.IsNullOrEmpty(label) ? (i + 1).ToString() : label;
                lines.Add($"Factor {name}: {RecordWords.Number(candidate.Factors[i].Value)}");
            }

            for (var i = 0; i < candidate.Modifiers.Count; i++) lines.Add(Modifier(candidate.Modifiers[i]));
            if (!string.IsNullOrEmpty(candidate.SubjectLabel))
                lines.Add("Subject worth " + RecordWords.Number(candidate.SubjectWorth));
            if (candidate.IsFallback) lines.Add("Fallback");
            if (candidate.Held) lines.Add("Held as the running action");
            lines.Add("Id " + candidate.OptionId);
            return lines;
        }

        #endregion

        #region Helpers

        private static string Modifier(in ModifierRecord modifier)
        {
            var change = modifier.Change;
            var text = new StringBuilder("Modifier ").Append(modifier.Label).Append(':');
            if (change.WeightMultiplier != 1f)
                text.Append(" weight x").Append(RecordWords.Number(change.WeightMultiplier));
            if (change.TierShift != 0) text.Append(" tier ").Append(RecordWords.Signed(change.TierShift));
            if (change.Disables) text.Append(" disabled");
            if (change.Forces) text.Append(" forced");
            return text.ToString();
        }

        #endregion
    }
}
