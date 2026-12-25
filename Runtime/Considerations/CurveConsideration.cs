using System;
using Extensions.Inspector;
using UnityEngine;

namespace UtilityAI
{
    /**
     * <summary>A reading, placed within a range and turned into a factor by a curve. A range written backwards is
     * swapped; a range of no width is a step at its value. A missing reading gives 1.</summary>
     */
    [Serializable]
    public sealed class CurveConsideration<TContext> : IConsideration<TContext>, IRangedConsideration
    {
        #region Inspector Fields

        [SerializeField, Tooltip("The name shown in records.")]
        private string label;

        [SerializeReference, SubclassPicker, Tooltip("The number judged.")]
        private IReading<TContext> reading;

        [SerializeField, Tooltip("The reading at the curve's left end.")]
        private float min;

        [SerializeField, Tooltip("The reading at the curve's right end.")]
        private float max = 1f;

        [SerializeReference, SubclassPicker, Tooltip("The shape over the range. Empty: linear.")]
        private IResponseCurve curve = new LinearCurve();

        #endregion

        #region Private Fields

        [NonSerialized] private bool _warnedReading;
        [NonSerialized] private bool _warnedBackwards;
        [NonSerialized] private bool _warnedNoWidth;

        #endregion

        #region Properties

        /** <summary>The name shown in records.</summary> */
        public string Label { get => string.IsNullOrEmpty(label) ? "Curve" : label; set => label = value; }

        /** <summary>The number judged.</summary> */
        public IReading<TContext> Reading { get => reading; set => reading = value; }

        /** <summary>The low end of the range.</summary> */
        public float Min { get => min; set => min = value; }

        /** <summary>The high end of the range.</summary> */
        public float Max { get => max; set => max = value; }

        /** <summary>The shape over the range.</summary> */
        public IResponseCurve Curve { get => curve; set => curve = value; }

        string IRangedConsideration.AuthoredLabel => label;

        AuthoredPart IRangedConsideration.AuthoredReading => new(reading);

        string IRangedConsideration.Unit => reading?.Unit ?? string.Empty;

        Vector2 IRangedConsideration.ReadingRange => reading?.DefaultRange ?? new Vector2(0f, 1f);

        #endregion

        #region Public API

        /** <summary>An empty consideration, for serialization.</summary> */
        public CurveConsideration() { }

        /** <summary>A reading over its default range.</summary> */
        public CurveConsideration(IReading<TContext> reading, IResponseCurve curve = null)
            : this(reading, reading.DefaultRange.x, reading.DefaultRange.y, curve) { }

        /** <summary>A reading over a range.</summary> */
        public CurveConsideration(IReading<TContext> reading, float min, float max, IResponseCurve curve = null)
        {
            this.reading = reading;
            this.min = min;
            this.max = max;
            this.curve = curve ?? new LinearCurve();
        }

        /** <summary>The factor now.</summary> */
        public float Evaluate(TContext context, OptionHistory history)
        {
            if (reading == null)
            {
                Warn(ref _warnedReading, "UtilityAI: a curve consideration has no reading; it reads as 1.");
                return 1f;
            }

            var value = reading.Read(context, history);
            if (float.IsNaN(value)) return value;
            var position = Position(value);
            return Mathf.Clamp01(curve?.Evaluate(position) ?? position);
        }

        #endregion

        #region Helpers

        private float Position(float value)
        {
            if (min > max) Warn(ref _warnedBackwards, "UtilityAI: a consideration's range is backwards; it is swapped.");
            if (min == max) Warn(ref _warnedNoWidth, "UtilityAI: a consideration's range has no width; it is a step.");
            return RangePosition.Of(value, min, max);
        }

        private static void Warn(ref bool warned, string message)
        {
            if (warned) return;
            warned = true;
            Debug.LogWarning(message);
        }

        #endregion
    }
}
