namespace UtilityAI.EditorTools.Tests
{
    /** <summary>An action that says what it is.</summary> */
    public sealed class SummedDeed : IOptionSummary
    {
        #region Properties

        /** <summary>The line.</summary> */
        public string Summary { get; }

        #endregion

        #region Public API

        /** <summary>A deed of this line.</summary> */
        public SummedDeed(string summary) => Summary = summary;

        #endregion
    }
}
