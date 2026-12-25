namespace UtilityAI
{
    /** <summary>A modifier's change to a candidate.</summary> */
    public readonly struct ModifierRecord
    {
        #region Properties

        /** <summary>The modifier's name.</summary> */
        public string Label { get; }

        /** <summary>What it changed.</summary> */
        public OptionModification Change { get; }

        #endregion

        #region Public API

        /** <summary>A change.</summary> */
        public ModifierRecord(string label, OptionModification change)
        {
            Label = label;
            Change = change;
        }

        #endregion
    }
}
