using System;
using UnityEngine;

namespace UtilityAI.Tests
{
    /** <summary>A named action.</summary> */
    [Serializable]
    public sealed class ProbeAction
    {
        #region Properties

        /** <summary>The name.</summary> */
        [field: SerializeField, Tooltip("The name.")]
        public string Name { get; private set; }

        #endregion

        #region Public API

        /** <summary>An unnamed action, for serialization.</summary> */
        public ProbeAction() { }

        /** <summary>An action of this name.</summary> */
        public ProbeAction(string name) => Name = name;

        #endregion
    }
}
