using System;
using Extensions.Logic;
using UnityEngine;

namespace UtilityAI.Tests
{
    /** <summary>Holds while the context has the named fact.</summary> */
    [Serializable]
    public sealed class Fact : ICondition<ProbeContext>
    {
        #region Inspector Fields

        [SerializeField, Tooltip("The fact that must hold.")]
        private string fact;

        #endregion

        #region Public API

        /** <summary>An empty condition, for serialization.</summary> */
        public Fact() { }

        /** <summary>A condition on this fact.</summary> */
        public Fact(string name) => fact = name;

        /** <summary>Whether the fact holds.</summary> */
        public bool Evaluate(ProbeContext context) => context.Facts.Contains(fact);

        #endregion
    }
}
