using System;
using Extensions.Logic;

namespace UtilityAI.Samples
{
    /** <summary>The rival being judged is nearly down.</summary> */
    [Serializable]
    public sealed class SubjectIsWeak : ICondition<DuelContext>
    {
        #region Public API

        /** <summary>Whether it holds.</summary> */
        public bool Evaluate(DuelContext context) => context.Subject != null && context.Subject.Health <= 0.3f;

        #endregion
    }
}
