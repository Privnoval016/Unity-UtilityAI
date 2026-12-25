namespace UtilityAI.EditorTools
{
    /** <summary>Which fields act under the current settings, and what a zero in one means.</summary> */
    public static class FieldModes
    {
        #region Public API

        /** <summary>Whether Best Share is read.</summary> */
        public static bool ShowsBestShare(WithinTier within) => within == WithinTier.BestShare;

        /** <summary>Whether Top N is read.</summary> */
        public static bool ShowsTopN(WithinTier within) => within == WithinTier.TopN;

        /** <summary>Whether there is a cooldown to count from somewhere.</summary> */
        public static bool ShowsCooldownFrom(int commits, float seconds) => commits > 0 || seconds > 0f;

        /** <summary>Whether the reasoner's subject worth is read.</summary> */
        public static bool ShowsSubjectWeight(ChoiceOrder order, bool suppliesSubjects) =>
            order != ChoiceOrder.OptionFirst || suppliesSubjects;

        /** <summary>Whether an option's subject step is read.</summary> */
        public static bool ShowsSubjectStep(ChoiceOrder order, bool takesSubjects) =>
            order == ChoiceOrder.OptionFirst && takesSubjects;

        /** <summary>Whether an option's Advanced section starts open: something in it was set or is at fault.</summary> */
        public static bool OpensAdvanced(float commitTime, bool subjects, bool subjectWeight, bool stepChanged,
            bool atFault) =>
            commitTime != 0f || subjects || subjectWeight || stepChanged || atFault;

        /** <summary>What 0 means in a limit; empty for a field where it means nothing special.</summary> */
        public static string ZeroText(string field) => field switch
        {
            "perLifetime" => "no limit",
            "mostInARow" => "no limit",
            "cooldownCommits" => "none",
            "cooldownSeconds" => "none",
            "commitTime" => "not held",
            _ => string.Empty
        };

        #endregion
    }
}
