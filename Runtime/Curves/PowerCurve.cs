using System;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>The position raised to a power: above 1 rises late, below 1 rises early.</summary> */
    [Serializable]
    public sealed class PowerCurve : FormulaCurve
    {
        #region Inspector Fields

        [SerializeField, Min(0.01f), Tooltip("Above 1 rises late, below 1 rises early.")]
        private float exponent = 2f;

        #endregion

        #region Public API

        /** <summary>A square.</summary> */
        public PowerCurve() { }

        /** <summary>This power.</summary> */
        public PowerCurve(float exponent) => this.exponent = exponent;

        #endregion

        #region Helpers

        protected override float Shape(float position) => Mathf.Pow(position, exponent);

        #endregion
    }
}
