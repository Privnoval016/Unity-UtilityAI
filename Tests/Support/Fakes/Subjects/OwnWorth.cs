using System;

namespace UtilityAI.Tests
{
    /** <summary>Each subject's own worth.</summary> */
    [Serializable]
    public sealed class OwnWorth : ISubjectWeight<ProbeContext, ProbeSubject>
    {
        #region Public API

        /** <summary>The subject's worth.</summary> */
        public float Weigh(ProbeContext context, ProbeSubject subject) => subject.Worth;

        #endregion
    }
}
