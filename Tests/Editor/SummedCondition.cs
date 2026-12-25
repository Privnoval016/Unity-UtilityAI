using Extensions.Logic;
using UtilityAI.Tests;

namespace UtilityAI.EditorTools.Tests
{
    /** <summary>A condition that never holds and says what it asks.</summary> */
    public sealed class SummedCondition : ICondition<ProbeContext>, IOptionSummary
    {
        #region Properties

        /** <summary>The line.</summary> */
        public string Summary => "Health below a third";

        #endregion

        #region Public API

        /** <summary>Never.</summary> */
        public bool Evaluate(ProbeContext context) => false;

        #endregion
    }
}
