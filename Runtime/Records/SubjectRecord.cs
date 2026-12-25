namespace UtilityAI
{
    /** <summary>A row of a reasoner's subject table under Subject First or Together.</summary> */
    public readonly struct SubjectRecord
    {
        #region Properties

        /** <summary>The nesting level, 1 the top.</summary> */
        public int Depth { get; }

        /** <summary>The subject's name.</summary> */
        public string Label { get; }

        /** <summary>Its worth by the reasoner.</summary> */
        public float Worth { get; }

        /** <summary>Its chance of being the subject, 0 to 1.</summary> */
        public float Odds { get; }

        #endregion

        #region Public API

        /** <summary>A row.</summary> */
        public SubjectRecord(int depth, string label, float worth, float odds)
        {
            Depth = depth;
            Label = label;
            Worth = worth;
            Odds = odds;
        }

        #endregion
    }
}
