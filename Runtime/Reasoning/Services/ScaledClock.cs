using UnityEngine;

namespace UtilityAI
{
    /** <summary>The default clock: scaled game time, which stops with the time scale.</summary> */
    public sealed class ScaledClock : IClock
    {
        #region Properties

        /** <summary>The scaled time.</summary> */
        public double Now => Time.timeAsDouble;

        #endregion
    }
}
