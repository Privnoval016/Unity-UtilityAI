namespace UtilityAI
{
    /** <summary>Optional on a log source: a line shown under its name where its decisions are read.</summary> */
    public interface IDescribedLogSource
    {
        /** <summary>The line, or null or empty for none.</summary> */
        string Description { get; }
    }
}
