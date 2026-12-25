using System;
using UnityEngine;

namespace UtilityAI.Tests
{
    /** <summary>A subject equal by name, carrying the worth and factor the test fakes read.</summary> */
    [Serializable]
    public sealed class ProbeSubject : ISubjectLabel
    {
        #region Inspector Fields

        [SerializeField, Tooltip("The name.")]
        private string name;

        [SerializeField, Tooltip("Its worth.")]
        private float worth = 1f;

        [SerializeField, Tooltip("Its consideration factor.")]
        private float factor = 1f;

        #endregion

        #region Properties

        /** <summary>The name records show.</summary> */
        public string Label => name;

        /** <summary>Its worth.</summary> */
        public float Worth => worth;

        /** <summary>Its consideration factor.</summary> */
        public float Factor => factor;

        #endregion

        #region Public API

        /** <summary>An unnamed subject, for serialization.</summary> */
        public ProbeSubject() { }

        /** <summary>A subject.</summary> */
        public ProbeSubject(string name, float worth = 1f, float factor = 1f)
        {
            this.name = name;
            this.worth = worth;
            this.factor = factor;
        }

        /** <summary>Equal by name.</summary> */
        public override bool Equals(object obj) => obj is ProbeSubject other && other.name == name;

        /** <summary>The name's hash.</summary> */
        public override int GetHashCode() => name?.GetHashCode() ?? 0;

        #endregion
    }
}
