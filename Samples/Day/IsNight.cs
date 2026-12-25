using System;
using Extensions.Logic;

namespace UtilityAI.Samples
{
    /** <summary>The hours for sleeping.</summary> */
    [Serializable]
    public sealed class IsNight : ICondition<DayContext>
    {
        #region Public API

        /** <summary>Whether it holds.</summary> */
        public bool Evaluate(DayContext context) => context.Hour >= 21f || context.Hour < 6f;

        #endregion
    }
}
