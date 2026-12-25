using System;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>A fixed number.</summary> */
    [Serializable]
    public sealed class ConstantReading<TContext> : IReading<TContext>
    {
        #region Inspector Fields

        [SerializeField, Tooltip("The number read.")]
        private float value;

        #endregion

        #region Properties

        /** <summary>A plain value.</summary> */
        public string Unit => "value";

        /** <summary>0 to 1.</summary> */
        public Vector2 DefaultRange => new(0f, 1f);

        #endregion

        #region Public API

        /** <summary>Zero, for serialization.</summary> */
        public ConstantReading() { }

        /** <summary>This number.</summary> */
        public ConstantReading(float value) => this.value = value;

        /** <summary>The number.</summary> */
        public float Read(TContext context, OptionHistory history) => value;

        #endregion
    }
}
