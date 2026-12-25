using System.Collections.Generic;
using System.Globalization;

namespace UtilityAI
{
    /** <summary>How one candidate, an option on one subject or on none, was judged in a decision.</summary> */
    public sealed class CandidateRecord
    {
        #region Properties

        /** <summary>The option's full id.</summary> */
        public string OptionId { get; internal set; }

        /** <summary>The option's name.</summary> */
        public string Label { get; internal set; }

        /** <summary>The subject's name; null for a candidate without one.</summary> */
        public string SubjectLabel { get; internal set; }

        /** <summary>The subject's worth to this option; 0 when not weighed.</summary> */
        public float SubjectWorth { get; internal set; }

        /** <summary>The nesting level, 1 the top; a nested candidate follows its parent.</summary> */
        public int Depth { get; internal set; }

        /** <summary>Whether it is flagged as the fallback.</summary> */
        public bool IsFallback { get; internal set; }

        /** <summary>The option's gate, held by reference so the reason it failed can be named when read.</summary> */
        public AuthoredPart Gate { get; internal set; }

        /** <summary>The authored tier.</summary> */
        public int BaseTier { get; internal set; }

        /** <summary>The sum of the boosts that applied.</summary> */
        public int TierBoost { get; internal set; }

        /** <summary>The tier after boosts and modifiers.</summary> */
        public int Tier { get; internal set; }

        /** <summary>The authored weight.</summary> */
        public float BaseWeight { get; internal set; }

        /** <summary>The product of the weight's factors.</summary> */
        public float Factor { get; internal set; }

        /** <summary>Each consideration's factor, in the option's order.</summary> */
        public List<FactorRecord> Factors { get; } = new();

        /** <summary>The multiplier for being the current choice; 1 when it is not.</summary> */
        public float Inertia { get; internal set; }

        /** <summary>Whether it is the running action, held by a commit time.</summary> */
        public bool Held { get; internal set; }

        /** <summary>The weight after factors, modifiers and inertia.</summary> */
        public float FinalWeight { get; internal set; }

        /** <summary>Its chance in its reasoner's roll, 0 to 1.</summary> */
        public float Odds { get; internal set; }

        /** <summary>Why it could not be chosen.</summary> */
        public DropReason Drop { get; internal set; }

        /** <summary>Commits or seconds left of a cooldown.</summary> */
        public float DropAmount { get; internal set; }

        /** <summary>The modifiers that changed it.</summary> */
        public List<ModifierRecord> Modifiers { get; } = new();

        /** <summary>The reason in words, empty when not dropped. Builds a string.</summary> */
        public string DropDetail => Drop switch
        {
            DropReason.None => string.Empty,
            DropReason.Disabled => "Disabled by a modifier",
            DropReason.GateFalse => "When false",
            DropReason.PerLifetime => "Used up",
            DropReason.Cooldown => "Cooldown: " + DropAmount.ToString("0", CultureInfo.InvariantCulture) + " left",
            DropReason.CooldownSeconds => "Cooldown: " + DropAmount.ToString("0.0", CultureInfo.InvariantCulture) + "s left",
            DropReason.MostInARow => "Too many in a row",
            DropReason.OnlyAfter => "Only after another choice",
            DropReason.NeverAfter => "Never after the last choice",
            DropReason.ZeroWeight => "Weight is 0",
            DropReason.NonFiniteWeight => "Weight is not a number",
            DropReason.NoSubject => "No subject",
            DropReason.MissingEntry => "Missing entry or action",
            DropReason.EmptyChild => "Nothing usable inside",
            DropReason.SelfReference => "Reaches itself",
            DropReason.TooDeep => "Nested too deep",
            _ => Drop.ToString()
        };

        #endregion

        #region Helpers

        internal void Clear()
        {
            OptionId = null;
            Label = null;
            SubjectLabel = null;
            SubjectWorth = 0f;
            Depth = 0;
            IsFallback = false;
            Gate = default;
            BaseTier = 0;
            TierBoost = 0;
            Tier = 0;
            BaseWeight = 0f;
            Factor = 0f;
            FinalWeight = 0f;
            Odds = 0f;
            Drop = DropReason.None;
            DropAmount = 0f;
            Modifiers.Clear();
            Factors.Clear();
            Inertia = 1f;
            Held = false;
        }

        internal CandidateRecord Copy()
        {
            var copy = new CandidateRecord();
            copy.OptionId = OptionId;
            copy.Label = Label;
            copy.SubjectLabel = SubjectLabel;
            copy.SubjectWorth = SubjectWorth;
            copy.Depth = Depth;
            copy.IsFallback = IsFallback;
            copy.Gate = Gate;
            copy.BaseTier = BaseTier;
            copy.TierBoost = TierBoost;
            copy.Tier = Tier;
            copy.BaseWeight = BaseWeight;
            copy.Factor = Factor;
            copy.FinalWeight = FinalWeight;
            copy.Odds = Odds;
            copy.Drop = Drop;
            copy.DropAmount = DropAmount;
            copy.Modifiers.AddRange(Modifiers);
            copy.Factors.AddRange(Factors);
            copy.Inertia = Inertia;
            copy.Held = Held;
            return copy;
        }

        #endregion
    }
}
