using System;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>An S shape, 1 / (1 + e^(-steepness (position - midpoint))).</summary> */
    [Serializable]
    public sealed class LogisticCurve : FormulaCurve
    {
        #region Inspector Fields

        [SerializeField, Range(0f, 1f), Tooltip("Where the factor is a half.")]
        private float midpoint = 0.5f;

        [SerializeField, Min(0f), Tooltip("How sharply it turns at the midpoint.")]
        private float steepness = 10f;

        #endregion

        #region Public API

        /** <summary>Centred, moderately steep.</summary> */
        public LogisticCurve() { }

        /** <summary>This midpoint and steepness.</summary> */
        public LogisticCurve(float midpoint, float steepness)
        {
            this.midpoint = midpoint;
            this.steepness = steepness;
        }

        #endregion

        #region Helpers

        protected override float Shape(float position) => 1f / (1f + Mathf.Exp(-steepness * (position - midpoint)));

        #endregion
    }
}
