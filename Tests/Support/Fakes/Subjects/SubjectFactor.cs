using System;

namespace UtilityAI.Tests
{
    /** <summary>The factor of the subject being judged.</summary> */
    [Serializable]
    public sealed class SubjectFactor : IConsideration<ProbeContext>
    {
        #region Properties

        /** <summary>The name recorded.</summary> */
        public string Label => "subject";

        #endregion

        #region Public API

        /** <summary>The context subject's factor.</summary> */
        public float Evaluate(ProbeContext context, OptionHistory history) => context.Subject.Factor;

        #endregion
    }
}
