using System;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>Commits since the option was last used; never used reads as the range's top.</summary> */
    [Serializable]
    public sealed class DecisionsSinceChosen<TContext> : IReading<TContext>
    {
        #region Properties

        /** <summary>decisions.</summary> */
        public string Unit => "decisions";

        /** <summary>0 to 10.</summary> */
        public Vector2 DefaultRange => new(0f, 10f);

        #endregion

        #region Public API

        /** <summary>The commits since its last use.</summary> */
        public float Read(TContext context, OptionHistory history) => history.CommitsSinceChosen;

        #endregion
    }
}
