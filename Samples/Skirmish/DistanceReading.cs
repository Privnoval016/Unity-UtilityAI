using System;
using UnityEngine;

namespace UtilityAI.Samples
{
    /** <summary>How far the rival is.</summary> */
    [Serializable]
    public sealed class DistanceReading : IReading<SkirmishContext>
    {
        #region Properties

        /** <summary>metres.</summary> */
        public string Unit => "metres";

        /** <summary>The usual span.</summary> */
        public Vector2 DefaultRange => new(0f, 10f);

        #endregion

        #region Public API

        /** <summary>The number now.</summary> */
        public float Read(SkirmishContext context, OptionHistory history) => context.Distance;

        #endregion
    }
}
