using System.Collections.Generic;

namespace UtilityAI.Tests
{
    /** <summary>A context of named facts.</summary> */
    public sealed class ProbeContext : ISubjectContext<ProbeSubject>
    {
        #region Properties

        /** <summary>The facts that currently hold.</summary> */
        public HashSet<string> Facts { get; } = new();

        /** <summary>The subject being judged.</summary> */
        public ProbeSubject Subject { get; set; }

        #endregion
    }
}
