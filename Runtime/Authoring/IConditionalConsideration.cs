namespace UtilityAI
{
    /** <summary>Optional on a consideration: it depends on a condition.</summary> */
    public interface IConditionalConsideration
    {
        /** <summary>The written label; empty when none was.</summary> */
        string AuthoredLabel { get; }

        /** <summary>The condition.</summary> */
        AuthoredPart AuthoredCondition { get; }
    }
}
