using System;
using Extensions.Logic;

namespace UtilityAI.Samples
{
    /** <summary>A blow is coming.</summary> */
    [Serializable]
    public sealed class IsThreatened : ICondition<SkirmishContext>
    {
        #region Public API

        /** <summary>Whether it holds.</summary> */
        public bool Evaluate(SkirmishContext context) => context.Threatened;

        #endregion
    }
}
