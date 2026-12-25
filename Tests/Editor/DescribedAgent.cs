namespace UtilityAI.EditorTools.Tests
{
    /** <summary>A made agent with a line about itself.</summary> */
    public sealed class DescribedAgent : MadeAgent, IDescribedLogSource
    {
        #region Properties

        /** <summary>The line.</summary> */
        public string Description { get; }

        #endregion

        #region Public API

        /** <summary>An agent of this name and line.</summary> */
        public DescribedAgent(string name, string description) : base(name) => Description = description;

        #endregion
    }
}
