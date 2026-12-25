namespace UtilityAI.Samples
{
    /** <summary>Someone a duelist can strike.</summary> */
    public sealed class Rival : ISubjectLabel
    {
        #region Properties

        /** <summary>The name.</summary> */
        public string Label { get; }

        /** <summary>Health left, 0 to 1.</summary> */
        public float Health { get; set; } = 1f;

        /** <summary>How much this rival is worth going after.</summary> */
        public float Threat { get; set; } = 1f;

        #endregion

        #region Public API

        /** <summary>A rival of this name.</summary> */
        public Rival(string label) => Label = label;

        #endregion
    }
}
