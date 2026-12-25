namespace UtilityAI.EditorTools
{
    /** <summary>Names the drawers show where the field's own reads poorly; null keeps the field's own.</summary> */
    public static class FieldNames
    {
        #region Public API

        /** <summary>A field of an option or its limits.</summary> */
        public static string Option(string field) => field switch
        {
            "perLifetime" => "Max Uses",
            "cooldownCommits" => "Cooldown (choices)",
            "isFallback" => "Fallback",
            _ => null
        };

        /** <summary>A field of a tier boost.</summary> */
        public static string Boost(string field) => field == "amount" ? "Tier Bonus" : null;

        /** <summary>A field of a condition consideration.</summary> */
        public static string Condition(string field) => field == "otherwise" ? "While False" : null;

        #endregion
    }
}
