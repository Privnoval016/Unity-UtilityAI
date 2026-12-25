namespace UtilityAI
{
    /** <summary>One modifier's change to one option. The default value changes nothing.</summary> */
    public readonly struct OptionModification
    {
        #region Private Fields

        private readonly float _weightOffset;

        #endregion

        #region Properties

        /** <summary>Multiplies the weight.</summary> */
        public float WeightMultiplier => _weightOffset + 1f;

        /** <summary>Added to the tier.</summary> */
        public int TierShift { get; }

        /** <summary>Drops the option. Wins over forcing.</summary> */
        public bool Disables { get; }

        /** <summary>Puts only forced options in the roll, past their gate, limits, weight and tier.</summary> */
        public bool Forces { get; }

        /** <summary>Whether anything changes.</summary> */
        public bool IsNone => WeightMultiplier == 1f && TierShift == 0 && !Disables && !Forces;

        /** <summary>No change.</summary> */
        public static OptionModification None => default;

        /** <summary>Drops the option.</summary> */
        public static OptionModification Disable => new(1f, 0, true, false);

        /** <summary>Forces the option.</summary> */
        public static OptionModification Force => new(1f, 0, false, true);

        #endregion

        #region Public API

        /** <summary>Multiplies the weight.</summary> */
        public static OptionModification Weight(float multiplier) => new(multiplier, 0, false, false);

        /** <summary>Moves the tier.</summary> */
        public static OptionModification Tier(int shift) => new(1f, shift, false, false);

        #endregion

        #region Helpers

        private OptionModification(float multiplier, int tierShift, bool disables, bool forces)
        {
            _weightOffset = multiplier - 1f;
            TierShift = tierShift;
            Disables = disables;
            Forces = forces;
        }

        #endregion
    }
}
