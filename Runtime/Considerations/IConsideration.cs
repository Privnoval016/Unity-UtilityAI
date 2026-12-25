namespace UtilityAI
{
    /** <summary>A factor, 0 to 1, on an option's weight. An option's factors multiply, so many shrink it.</summary> */
    public interface IConsideration<in TContext>
    {
        /** <summary>The name shown beside the factor in records.</summary> */
        string Label { get; }

        /** <summary>The factor now. It is clamped to 0 to 1; a non-finite one drops the option.</summary> */
        float Evaluate(TContext context, OptionHistory history);
    }
}
