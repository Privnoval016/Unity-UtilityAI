namespace UtilityAI.EditorTools
{
    /** <summary>What the window says when there is something to explain.</summary> */
    public static class WindowMessage
    {
        #region Public API

        /** <summary>The notice for the whole window, or empty.</summary> */
        public static string For(int agents, bool playing, bool ended)
        {
            if (agents == 0)
                return playing
                    ? "No agents are registered. Register an agent's log with DecisionLogRegistry."
                    : "No agents. Enter Play Mode; agents appear as they register.";
            return ended ? "Play has ended. These are the last records kept." : string.Empty;
        }

        /** <summary>The notice for an agent without records, or empty.</summary> */
        public static string For(AgentSnapshot agent)
        {
            if (agent.Records.Count > 0) return string.Empty;
            return agent.Recording ? "No decisions recorded yet." : "Recording is off for this agent.";
        }

        #endregion
    }
}
