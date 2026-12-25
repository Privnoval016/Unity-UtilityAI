using System.Collections.Generic;

namespace UtilityAI.EditorTools
{
    /** <summary>Reads every registered agent into copies.</summary> */
    public static class AgentCapture
    {
        #region Public API

        /** <summary>Snapshots of the agents, reusing the copies the previous read already made.</summary> */
        public static List<AgentSnapshot> Take(IReadOnlyList<IDecisionLogSource> sources,
            IReadOnlyList<AgentSnapshot> previous)
        {
            var taken = new List<AgentSnapshot>(sources.Count);
            for (var i = 0; i < sources.Count; i++) taken.Add(Read(sources[i], Held(previous, sources[i])));
            return taken;
        }

        #endregion

        #region Helpers

        private static AgentSnapshot Held(IReadOnlyList<AgentSnapshot> previous, IDecisionLogSource source)
        {
            for (var i = 0; previous != null && i < previous.Count; i++)
                if (ReferenceEquals(previous[i].Source, source))
                    return previous[i];
            return null;
        }

        private static AgentSnapshot Read(IDecisionLogSource source, AgentSnapshot held)
        {
            var target = source.Target;
            var gone = !ReferenceEquals(target, null) && target == null;
            var name = gone && held != null ? held.Name : source.Name;
            var description = gone && held != null
                ? held.Description
                : new AuthoredPart(source).Capability<IDescribedLogSource>()?.Description;
            var log = source.Log;
            var records = new List<DecisionRecord>(log.Count);
            for (var age = 0; age < log.Count; age++) records.Add(Kept(held, log[age].Number) ?? log[age].Copy());
            return new AgentSnapshot(source, name, target, log.Recording, records, description);
        }

        private static DecisionRecord Kept(AgentSnapshot held, int number)
        {
            for (var i = 0; held != null && i < held.Records.Count; i++)
                if (held.Records[i].Number == number)
                    return held.Records[i];
            return null;
        }

        #endregion
    }
}
