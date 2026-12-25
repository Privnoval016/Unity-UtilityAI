using UnityEngine;

namespace UtilityAI
{
    /** <summary>Reading a value through a range and a curve.</summary> */
    public static class ResponseCurves
    {
        #region Public API

        /**
         * <summary>The curve's factor, 0 to 1, where the value stands in the range: a backwards range is swapped, one of
         * no width is a step, no curve is linear. A value that is not a number is given back as it is, which drops a
         * candidate weighed by it.</summary>
         */
        public static float At(this IResponseCurve curve, float value, float min, float max)
        {
            if (float.IsNaN(value)) return value;
            var position = RangePosition.Of(value, min, max);
            return Mathf.Clamp01(curve?.Evaluate(position) ?? position);
        }

        #endregion
    }
}
