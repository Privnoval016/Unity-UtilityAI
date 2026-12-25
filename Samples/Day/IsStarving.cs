using System;
using Extensions.Logic;

namespace UtilityAI.Samples
{
    /** <summary>Hunger is past bearing.</summary> */
    [Serializable]
    public sealed class IsStarving : ICondition<DayContext>
    {
        #region Public API

        /** <summary>Whether it holds.</summary> */
        public bool Evaluate(DayContext context) => context.Hunger >= 0.85f;

        #endregion
    }
}
