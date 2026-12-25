using UnityEngine;

namespace UtilityAI
{
    /** <summary>A number taken from the context or the option's past.</summary> */
    public interface IReading<in TContext>
    {
        /** <summary>What the number counts, for display.</summary> */
        string Unit { get; }

        /** <summary>The range it usually spans: x the low end, y the high.</summary> */
        Vector2 DefaultRange { get; }

        /** <summary>The number now. Positive infinity reads as past the top of any range.</summary> */
        float Read(TContext context, OptionHistory history);
    }
}
