namespace UtilityAI
{
    /** <summary>One consideration's factor on a candidate.</summary> */
    public readonly struct FactorRecord
    {
        #region Properties

        /** <summary>The consideration's name.</summary> */
        public string Label { get; }

        /** <summary>The factor used, 0 to 1.</summary> */
        public float Value { get; }

        #endregion

        #region Public API

        /** <summary>A factor.</summary> */
        public FactorRecord(string label, float value)
        {
            Label = label;
            Value = value;
        }

        #endregion
    }
}
