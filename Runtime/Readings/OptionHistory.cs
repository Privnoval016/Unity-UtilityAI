namespace UtilityAI
{
    /** <summary>One option's past in the agent's memory, as it stands at this decision.</summary> */
    public readonly struct OptionHistory
    {
        #region Properties

        /** <summary>Times used.</summary> */
        public int TimesChosen { get; }

        /** <summary>Commits since its last use; positive infinity when never used.</summary> */
        public float CommitsSinceChosen { get; }

        /** <summary>Clock seconds since its last use began; positive infinity when never used.</summary> */
        public float SecondsSinceChosen { get; }

        /** <summary>The past of an option never used.</summary> */
        public static OptionHistory Never => new(0, float.PositiveInfinity, float.PositiveInfinity);

        #endregion

        #region Public API

        /** <summary>A past.</summary> */
        public OptionHistory(int timesChosen, float commitsSinceChosen, float secondsSinceChosen)
        {
            TimesChosen = timesChosen;
            CommitsSinceChosen = commitsSinceChosen;
            SecondsSinceChosen = secondsSinceChosen;
        }

        #endregion
    }
}
