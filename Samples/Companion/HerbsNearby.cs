using System;
using Extensions.Logic;

namespace UtilityAI.Samples
{
    /** <summary>There are herbs to pick.</summary> */
    [Serializable]
    public sealed class HerbsNearby : ICondition<CompanionContext>
    {
        #region Public API

        /** <summary>Whether it holds.</summary> */
        public bool Evaluate(CompanionContext context) => context.HerbsNearby;

        #endregion
    }
}
