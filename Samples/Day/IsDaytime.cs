using System;
using Extensions.Logic;

namespace UtilityAI.Samples
{
    /** <summary>The working hours.</summary> */
    [Serializable]
    public sealed class IsDaytime : ICondition<DayContext>
    {
        #region Public API

        /** <summary>Whether it holds.</summary> */
        public bool Evaluate(DayContext context) => context.Hour >= 8f && context.Hour < 18f;

        #endregion
    }
}
