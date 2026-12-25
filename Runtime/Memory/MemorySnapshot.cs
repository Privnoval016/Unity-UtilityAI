using System;
using System.Collections.Generic;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>An agent's history as plain serializable data.</summary> */
    [Serializable]
    public sealed class MemorySnapshot
    {
        #region Properties

        /** <summary>The commit counter.</summary> */
        [field: SerializeField, Tooltip("The commit counter.")]
        public int Commits { get; set; }

        /** <summary>Each used option's history.</summary> */
        [field: SerializeField, Tooltip("Each used option's history.")]
        public List<OptionSnapshot> Options { get; private set; } = new();

        /** <summary>The last commit's chain.</summary> */
        [field: SerializeField, Tooltip("The last commit's full ids, top first.")]
        public List<string> Last { get; private set; } = new();

        /** <summary>The running action's chain.</summary> */
        [field: SerializeField, Tooltip("The running action's full ids, top first.")]
        public List<string> Running { get; private set; } = new();

        #endregion
    }
}
