namespace UtilityAI.Samples
{
    /** <summary>What a skirmisher sees.</summary> */
    public sealed class SkirmishContext
    {
        #region Properties

        /** <summary>Distance to the rival.</summary> */
        public float Distance { get; set; }

        /** <summary>Whether the rival is about to strike.</summary> */
        public bool Threatened { get; set; }

        #endregion
    }
}
