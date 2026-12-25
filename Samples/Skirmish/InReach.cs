using System;
using Extensions.Logic;

namespace UtilityAI.Samples
{
    /** <summary>The rival is near enough to hit.</summary> */
    [Serializable]
    public sealed class InReach : ICondition<SkirmishContext>
    {
        #region Public API

        /** <summary>Whether it holds.</summary> */
        public bool Evaluate(SkirmishContext context) => context.Distance <= 2f;

        #endregion
    }
}
