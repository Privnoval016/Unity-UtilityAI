using System;
using UnityEngine;

namespace UtilityAI.Tests
{
    /** <summary>One worth for every subject.</summary> */
    [Serializable]
    public sealed class FixedWorth : ISubjectWeight<ProbeContext, ProbeSubject>
    {
        #region Inspector Fields

        [SerializeField, Tooltip("The worth.")]
        private float worth;

        #endregion

        #region Public API

        /** <summary>Zero, for serialization.</summary> */
        public FixedWorth() { }

        /** <summary>This worth.</summary> */
        public FixedWorth(float worth) => this.worth = worth;

        /** <summary>The worth.</summary> */
        public float Weigh(ProbeContext context, ProbeSubject subject) => worth;

        #endregion
    }
}
