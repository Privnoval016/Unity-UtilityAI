using System;
using UnityEngine;

namespace UtilityAI.Samples
{
    /** <summary>How hungry the villager is.</summary> */
    [Serializable]
    public sealed class HungerReading : IReading<DayContext>
    {
        #region Properties

        /** <summary>hunger.</summary> */
        public string Unit => "hunger";

        /** <summary>The usual span.</summary> */
        public Vector2 DefaultRange => new(0f, 1f);

        #endregion

        #region Public API

        /** <summary>The number now.</summary> */
        public float Read(DayContext context, OptionHistory history) => context.Hunger;

        #endregion
    }
}
