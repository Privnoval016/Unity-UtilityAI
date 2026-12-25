using System.Collections.Generic;
using System.Globalization;

namespace UtilityAI
{
    /** <summary>How one option was judged in a decision.</summary> */
    public sealed class CandidateRecord
    {
        #region Properties

        /** <summary>The option's full id.</summary> */
        public string OptionId { get; internal set; }

        /** <summary>The option's name.</summary> */
        public string Label { get; internal set; }

        /** <summary>The nesting level, 1 the top; a nested candidate follows its parent.</summary> */
        public int Depth { get; internal set; }

        /** <summary>Whether it is flagged as the fallback.</summary> */
        public bool IsFallback { get; internal set; }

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

        /** <summary>The weight after factors and modifiers.</summary> */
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
            Depth = 0;
            IsFallback = false;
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
        }

        internal CandidateRecord Copy()
        {
            var copy = new CandidateRecord();
            copy.OptionId = OptionId;
            copy.Label = Label;
            copy.Depth = Depth;
            copy.IsFallback = IsFallback;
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
            return copy;
        }

        #endregion
    }
}
