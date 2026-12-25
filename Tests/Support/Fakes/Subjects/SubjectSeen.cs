using System.Collections.Generic;
using Extensions.Logic;

namespace UtilityAI.Tests
{
    /** <summary>Notes the subject it is asked under; holds always, or only for one name.</summary> */
    public sealed class SubjectSeen : ICondition<ProbeContext>
    {
        #region Private Fields

        private readonly string _only;

        #endregion

        #region Properties

        /** <summary>The names asked under, in order; null for no subject.</summary> */
        public List<string> Seen { get; } = new();

        #endregion

        #region Public API

        /** <summary>Holds for this name, or for any when null.</summary> */
        public SubjectSeen(string only = null) => _only = only;

        /** <summary>Whether the subject passes.</summary> */
        public bool Evaluate(ProbeContext context)
        {
            Seen.Add(context.Subject?.Label);
            return _only == null || context.Subject?.Label == _only;
        }

        #endregion
    }
}
