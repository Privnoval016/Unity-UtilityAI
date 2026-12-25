using System;
using System.Collections.Generic;

namespace UtilityAI.EditorTools
{
    /** <summary>The names agents are listed by, and which match a search.</summary> */
    public static class AgentNames
    {
        #region Public API

        /** <summary>Each agent's listed name: repeated names are numbered in order, gone objects marked.</summary> */
        public static List<string> Of(IReadOnlyList<AgentSnapshot> agents)
        {
            var totals = new Dictionary<string, int>();
            foreach (var agent in agents)
            {
                totals.TryGetValue(Base(agent), out var total);
                totals[Base(agent)] = total + 1;
            }

            var seen = new Dictionary<string, int>();
            var names = new List<string>(agents.Count);
            foreach (var agent in agents)
            {
                var name = Base(agent);
                seen.TryGetValue(name, out var number);
                seen[name] = ++number;
                if (totals[name] > 1) name += " #" + number;
                names.Add(agent.Destroyed ? name + " (destroyed)" : name);
            }

            return names;
        }

        /** <summary>Whether a listed name holds the search text, ignoring case.</summary> */
        public static bool Matches(string name, string search) =>
            string.IsNullOrEmpty(search) || name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;

        #endregion

        #region Helpers

        private static string Base(AgentSnapshot agent) =>
            string.IsNullOrEmpty(agent.Name) ? "Unnamed agent" : agent.Name;

        #endregion
    }
}
