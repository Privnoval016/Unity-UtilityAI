using System;
using Extensions.Logic;

namespace UtilityAI.Samples
{
    /** <summary>There is ore to mine.</summary> */
    [Serializable]
    public sealed class OreNearby : ICondition<CompanionContext>
    {
        #region Public API

        /** <summary>Whether it holds.</summary> */
        public bool Evaluate(CompanionContext context) => context.OreNearby;

        #endregion
    }
}
