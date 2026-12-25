using System.Collections.Generic;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>An agent as last read: its name and copies of its records, which outlive it.</summary> */
    public sealed class AgentSnapshot
    {
        #region Properties

        /** <summary>The agent read.</summary> */
        public IDecisionLogSource Source { get; }

        /** <summary>The agent's own name.</summary> */
        public string Name { get; }

        /** <summary>The agent's own line about itself, or null.</summary> */
        public string Description { get; }

        /** <summary>The object to point at, or null.</summary> */
        public Object Target { get; }

        /** <summary>Whether it had an object and the object is gone.</summary> */
        public bool Destroyed => !ReferenceEquals(Target, null) && Target == null;

        /** <summary>Whether its log records.</summary> */
        public bool Recording { get; }

        /** <summary>Copies of its records, newest first.</summary> */
        public IReadOnlyList<DecisionRecord> Records { get; }

        #endregion

        #region Public API

        /** <summary>A read of an agent.</summary> */
        public AgentSnapshot(IDecisionLogSource source, string name, Object target, bool recording,
            IReadOnlyList<DecisionRecord> records, string description = null)
        {
            Source = source;
            Name = name;
            Target = target;
            Recording = recording;
            Records = records;
            Description = description;
        }

        #endregion
    }
}
