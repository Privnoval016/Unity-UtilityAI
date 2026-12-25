using System;
using UnityEngine;

namespace UtilityAI.Samples
{
    /** <summary>An action that is only a name; a game's own would say what to do.</summary> */
    [Serializable]
    public sealed class SampleAction : IOptionSummary
    {
        #region Inspector Fields

        [SerializeField, Tooltip("What is done.")]
        private string name;

        #endregion

        #region Properties

        /** <summary>What is done.</summary> */
        public string Name => name;

        string IOptionSummary.Summary => name;

        #endregion

        #region Public API

        /** <summary>An empty action, for serialization.</summary> */
        public SampleAction() { }

        /** <summary>An action of this name.</summary> */
        public SampleAction(string name) => this.name = name;

        #endregion
    }
}
