using UnityEngine;
using UtilityAI.Tests;

namespace UtilityAI.EditorTools.Tests
{
    /** <summary>An agent over a made memory.</summary> */
    public class MadeAgent : IDecisionLogSource
    {
        #region Properties

        /** <summary>Its memory.</summary> */
        public AgentMemory Memory { get; } = Probe.Memory();

        /** <summary>Its name.</summary> */
        public string Name { get; }

        /** <summary>Its log.</summary> */
        public DecisionLog Log => Memory.Log;

        /** <summary>Its object, or null.</summary> */
        public Object Target { get; set; }

        /** <summary>Its line, or null.</summary> */
        public string Description { get; set; }

        #endregion

        #region Public API

        /** <summary>An agent of this name.</summary> */
        public MadeAgent(string name) => Name = name;

        #endregion
    }
}
