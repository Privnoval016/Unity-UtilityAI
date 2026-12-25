using System;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>A curve given by a formula, clamped to 0 to 1, optionally turned upside down.</summary> */
    [Serializable]
    public abstract class FormulaCurve : IResponseCurve
    {
        #region Inspector Fields

        [SerializeField, Tooltip("Use 1 minus the shape, so a low reading scores high.")]
        private bool inverted;

        #endregion

        #region Properties

        /** <summary>Whether the factor is 1 minus the shape.</summary> */
        public bool Inverted { get => inverted; set => inverted = value; }

        #endregion

        #region Public API

        /** <summary>The factor at a position.</summary> */
        public float Evaluate(float position)
        {
            var shape = Mathf.Clamp01(Shape(Mathf.Clamp01(position)));
            return inverted ? 1f - shape : shape;
        }

        #endregion

        #region Helpers

        /** <summary>The formula, for a position from 0 to 1.</summary> */
        protected abstract float Shape(float position);

        #endregion
    }
}
