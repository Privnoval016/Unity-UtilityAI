using UnityEngine;

namespace UtilityAI
{
    /** <summary>An agent whose decisions can be inspected.</summary> */
    public interface IDecisionLogSource
    {
        /** <summary>The agent's name.</summary> */
        string Name { get; }

        /** <summary>Its log.</summary> */
        DecisionLog Log { get; }

        /** <summary>The object to point at, or null.</summary> */
        Object Target { get; }

        /** <summary>A line shown under the name where its decisions are read; null or empty for none.</summary> */
        string Description => null;
    }
}
