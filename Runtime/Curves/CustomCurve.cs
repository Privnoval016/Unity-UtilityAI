using System;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>A drawn curve over positions 0 to 1, clamped to 0 to 1. With no keys it is a constant 1.</summary> */
    [Serializable]
    public sealed class CustomCurve : IResponseCurve, IAuthoredCurve
    {
        #region Inspector Fields

        [SerializeField, Tooltip("The factor over the range, 0 to 1 on both axes.")]
        private AnimationCurve curve = AnimationCurve.Constant(0f, 1f, 1f);

        #endregion

        #region Private Fields

        [NonSerialized] private bool _warnedEmpty;

        #endregion

        #region Properties

        bool IAuthoredCurve.IsBlank => curve == null || curve.length == 0;

        #endregion

        #region Public API

        /** <summary>A constant 1.</summary> */
        public CustomCurve() { }

        /** <summary>This drawn curve.</summary> */
        public CustomCurve(AnimationCurve curve) => this.curve = curve;

        /** <summary>The factor at a position.</summary> */
        public float Evaluate(float position)
        {
            if (curve != null && curve.length > 0) return Mathf.Clamp01(curve.Evaluate(Mathf.Clamp01(position)));
            if (_warnedEmpty) return 1f;
            _warnedEmpty = true;
            Debug.LogWarning("UtilityAI: a custom curve has no keys; it reads as 1.");
            return 1f;
        }

        #endregion
    }
}
