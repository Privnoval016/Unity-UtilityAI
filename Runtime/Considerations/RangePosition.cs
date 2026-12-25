namespace UtilityAI
{
    /** <summary>Where a reading stands in a range, 0 to 1.</summary> */
    public static class RangePosition
    {
        #region Public API

        /** <summary>The position of a value: a backwards range is swapped, one of no width is a step.</summary> */
        public static float Of(float value, float min, float max)
        {
            var low = min < max ? min : max;
            var high = min < max ? max : min;
            if (value >= high) return 1f;
            return value <= low ? 0f : (value - low) / (high - low);
        }

        #endregion
    }
}
