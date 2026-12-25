using System;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>0 below the edge, 1 at it and above.</summary> */
    [Serializable]
    public sealed class StepCurve : FormulaCurve
    {
        #region Inspector Fields

        [SerializeField, Range(0f, 1f), Tooltip("The position at which the factor becomes 1.")]
        private float edge = 0.5f;

        #endregion

        #region Public API

        /** <summary>An edge at the middle.</summary> */
        public StepCurve() { }

        /** <summary>This edge.</summary> */
        public StepCurve(float edge) => this.edge = edge;

        #endregion

        #region Helpers

        protected override float Shape(float position) => position >= edge ? 1f : 0f;

        #endregion
    }
}
