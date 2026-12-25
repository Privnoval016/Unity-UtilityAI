namespace UtilityAI.Samples
{
    /** <summary>What a companion knows.</summary> */
    public sealed class CompanionContext
    {
        #region Properties

        /** <summary>Whether the one it follows is in danger.</summary> */
        public bool OwnerInDanger { get; set; }

        /** <summary>Whether the owner is badly hurt.</summary> */
        public bool OwnerHurt { get; set; }

        /** <summary>Whether herbs grow nearby.</summary> */
        public bool HerbsNearby { get; set; }

        /** <summary>Whether ore lies nearby.</summary> */
        public bool OreNearby { get; set; }

        #endregion
    }
}
