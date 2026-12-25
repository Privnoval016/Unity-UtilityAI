namespace UtilityAI
{
    /** <summary>One roll of a decision.</summary> */
    public readonly struct DrawRecord
    {
        #region Properties

        /** <summary>What it decided.</summary> */
        public DrawPurpose Purpose { get; }

        /** <summary>The nesting level, 1 the top.</summary> */
        public int Depth { get; }

        /** <summary>The value drawn.</summary> */
        public float Value { get; }

        #endregion

        #region Public API

        /** <summary>A roll.</summary> */
        public DrawRecord(DrawPurpose purpose, int depth, float value)
        {
            Purpose = purpose;
            Depth = depth;
            Value = value;
        }

        #endregion
    }
}
