namespace UtilityAI
{
    /** <summary>Optional on a consideration: it depends on a condition.</summary> */
    public interface IConditionalConsideration
    {
        /** <summary>The condition.</summary> */
        AuthoredPart AuthoredCondition { get; }
    }
}
