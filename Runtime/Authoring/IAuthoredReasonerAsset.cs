namespace UtilityAI
{
    /** <summary>An asset holding a shared reasoner.</summary> */
    public interface IAuthoredReasonerAsset
    {
        /** <summary>The reasoner.</summary> */
        IAuthoredReasoner AuthoredReasoner { get; }
    }
}
