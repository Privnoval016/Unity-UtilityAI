namespace UtilityAI
{
    /** <summary>A tier boost as authored.</summary> */
    public interface IAuthoredBoost
    {
        /** <summary>The condition.</summary> */
        AuthoredPart AuthoredCondition { get; }

        /** <summary>The tiers added while it holds.</summary> */
        int Amount { get; }
    }
}
