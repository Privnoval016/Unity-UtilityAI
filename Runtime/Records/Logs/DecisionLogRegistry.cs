using System;
using System.Collections.Generic;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>The agents currently open to inspection. An agent registers itself and unregisters when disposed.</summary> */
    public static class DecisionLogRegistry
    {
        #region Private Fields

        private static readonly List<IDecisionLogSource> Registered = new();

        #endregion

        #region Properties

        /** <summary>The registered agents, in registration order.</summary> */
        public static IReadOnlyList<IDecisionLogSource> Sources => Registered;

        /** <summary>Raised when an agent is added or removed.</summary> */
        public static event Action OnChanged = delegate { };

        #endregion

        #region Public API

        /** <summary>Adds an agent once.</summary> */
        public static void Register(IDecisionLogSource source)
        {
            if (source == null || Registered.Contains(source)) return;
            Registered.Add(source);
            OnChanged();
        }

        /** <summary>Removes an agent.</summary> */
        public static void Unregister(IDecisionLogSource source)
        {
            if (Registered.Remove(source)) OnChanged();
        }

        #endregion

        #region Helpers

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Clear()
        {
            Registered.Clear();
            OnChanged();
        }

        #endregion
    }
}
