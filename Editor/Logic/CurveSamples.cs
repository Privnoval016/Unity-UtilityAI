using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>A consideration's factor sampled across readings, for its preview.</summary> */
    public sealed class CurveSamples
    {
        #region Properties

        /** <summary>The reading at the first sample.</summary> */
        public float From { get; private set; }

        /** <summary>The reading at the last sample.</summary> */
        public float To { get; private set; }

        /** <summary>The factors, evenly spaced from <see cref="From"/> to <see cref="To"/>.</summary> */
        public float[] Factors { get; private set; }

        #endregion

        #region Public API

        /** <summary>Samples over the reading's usual span, widened to hold the consideration's range.</summary> */
        public static CurveSamples Of(IRangedConsideration consideration, int count = 64)
        {
            var span = consideration.ReadingRange;
            var from = Mathf.Min(span.x, consideration.Min, consideration.Max);
            var to = Mathf.Max(span.y, consideration.Min, consideration.Max);
            if (!(to > from)) to = from + 1f;

            var samples = new CurveSamples { From = from, To = to, Factors = new float[Mathf.Max(2, count)] };
            for (var i = 0; i < samples.Factors.Length; i++)
                samples.Factors[i] = At(consideration, Mathf.Lerp(from, to, i / (samples.Factors.Length - 1f)));
            return samples;
        }

        /** <summary>Whether a mark there says anything: not when it sits on an edge of the plot.</summary> */
        public static bool ShowsMarker(float across) => across > 0.001f && across < 0.999f;

        /** <summary>Where a reading falls across the samples, 0 to 1.</summary> */
        public float Across(float reading) => Mathf.InverseLerp(From, To, reading);

        #endregion

        #region Helpers

        private static float At(IRangedConsideration consideration, float reading)
        {
            var position = RangePosition.Of(reading, consideration.Min, consideration.Max);
            var curve = consideration.Curve;
            if (curve == null) return position;
            if (new AuthoredPart(curve).Capability<IAuthoredCurve>()?.IsBlank == true) return 1f;
            return Mathf.Clamp01(curve.Evaluate(position));
        }

        #endregion
    }
}
