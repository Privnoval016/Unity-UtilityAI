using System;
using Extensions.Logic;

namespace UtilityAI.Samples
{
    /** <summary>The owner is badly hurt.</summary> */
    [Serializable]
    public sealed class OwnerHurt : ICondition<CompanionContext>
    {
        #region Public API

        /** <summary>Whether it holds.</summary> */
        public bool Evaluate(CompanionContext context) => context.OwnerHurt;

        #endregion
    }
}
