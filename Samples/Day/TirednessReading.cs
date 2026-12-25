using System;
using UnityEngine;

namespace UtilityAI.Samples
{
    /** <summary>How tired the villager is.</summary> */
    [Serializable]
    public sealed class TirednessReading : IReading<DayContext>
    {
        #region Properties

        /** <summary>tiredness.</summary> */
        public string Unit => "tiredness";

        /** <summary>The usual span.</summary> */
        public Vector2 DefaultRange => new(0f, 1f);

        #endregion

        #region Public API

        /** <summary>The number now.</summary> */
        public float Read(DayContext context, OptionHistory history) => context.Tiredness;

        #endregion
    }
}
