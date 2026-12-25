using System;
using Extensions.Logic;

namespace UtilityAI.Samples
{
    /** <summary>The owner is in danger.</summary> */
    [Serializable]
    public sealed class OwnerInDanger : ICondition<CompanionContext>
    {
        #region Public API

        /** <summary>Whether it holds.</summary> */
        public bool Evaluate(CompanionContext context) => context.OwnerInDanger;

        #endregion
    }
}
