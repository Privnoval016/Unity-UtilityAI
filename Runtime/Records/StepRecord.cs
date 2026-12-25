namespace UtilityAI
{
    /** <summary>One choice made on the way to a decision, drawn or not.</summary> */
    public readonly struct StepRecord
    {
        #region Properties

        /** <summary>The nesting level, 1 the top.</summary> */
        public int Depth { get; }

        /** <summary>The order of the reasoner choosing.</summary> */
        public ChoiceOrder Order { get; }

        /** <summary>Whether an option or a subject was chosen.</summary> */
        public DrawPurpose Purpose { get; }

        /** <summary>The name of what was chosen.</summary> */
        public string Picked { get; }

        #endregion

        #region Public API

        /** <summary>A choice.</summary> */
        public StepRecord(int depth, ChoiceOrder order, DrawPurpose purpose, string picked)
        {
            Depth = depth;
            Order = order;
            Purpose = purpose;
            Picked = picked;
        }

        #endregion
    }
}
