using UnityEngine;

namespace UtilityAI
{
    /** <summary>A clock that ignores the time scale.</summary> */
    public sealed class UnscaledClock : IClock
    {
        #region Properties

        /** <summary>The unscaled time.</summary> */
        public double Now => Time.unscaledTimeAsDouble;

        #endregion
    }
}
