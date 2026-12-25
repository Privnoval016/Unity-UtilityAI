using System;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>How often the option has been used.</summary> */
    [Serializable]
    public sealed class TimesChosen<TContext> : IReading<TContext>
    {
        #region Properties

        /** <summary>times.</summary> */
        public string Unit => "times";

        /** <summary>0 to 10.</summary> */
        public Vector2 DefaultRange => new(0f, 10f);

        #endregion

        #region Public API

        /** <summary>The number of uses.</summary> */
        public float Read(TContext context, OptionHistory history) => history.TimesChosen;

        #endregion
    }
}
