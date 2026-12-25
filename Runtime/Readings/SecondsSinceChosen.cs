using System;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>Seconds since the option was last used; never used reads as the range's top.</summary> */
    [Serializable]
    public sealed class SecondsSinceChosen<TContext> : IReading<TContext>
    {
        #region Properties

        /** <summary>seconds.</summary> */
        public string Unit => "seconds";

        /** <summary>0 to 30.</summary> */
        public Vector2 DefaultRange => new(0f, 30f);

        #endregion

        #region Public API

        /** <summary>The seconds since its last use began.</summary> */
        public float Read(TContext context, OptionHistory history) => history.SecondsSinceChosen;

        #endregion
    }
}
