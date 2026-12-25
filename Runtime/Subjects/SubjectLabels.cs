namespace UtilityAI
{
    /** <summary>The one place a subject's name is asked for.</summary> */
    internal static class SubjectLabels
    {
        #region Public API

        /** <summary>The subject's own label, else its string form.</summary> */
        public static string Of<TSubject>(TSubject subject) =>
            subject is ISubjectLabel labelled ? labelled.Label : subject?.ToString();

        #endregion
    }
}
