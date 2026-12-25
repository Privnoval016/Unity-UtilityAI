using System.Collections.Generic;

namespace UtilityAI.Tests
{
    /** <summary>A source with nothing to offer.</summary> */
    public sealed class NoneNow<TSubject> : ISubjectSource<ProbeContext, TSubject>
    {
        #region Public API

        /** <summary>Adds nothing.</summary> */
        public void Collect(ProbeContext context, List<TSubject> subjects) { }

        #endregion
    }
}
