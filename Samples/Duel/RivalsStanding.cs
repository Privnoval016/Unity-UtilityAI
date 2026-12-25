using System;
using System.Collections.Generic;

namespace UtilityAI.Samples
{
    /** <summary>Lists the rivals with health left.</summary> */
    [Serializable]
    public sealed class RivalsStanding : ISubjectSource<DuelContext, Rival>
    {
        #region Public API

        /** <summary>Adds them in their fixed order.</summary> */
        public void Collect(DuelContext context, List<Rival> subjects)
        {
            foreach (var rival in context.Rivals)
                if (rival.Health > 0f)
                    subjects.Add(rival);
        }

        #endregion
    }
}
