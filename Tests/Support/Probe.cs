using System.Linq;
using NUnit.Framework;

namespace UtilityAI.Tests
{
    /** <summary>Builders and reads shared by the tests.</summary> */
    public static class Probe
    {
        #region Public API

        /** <summary>An option whose action carries its id.</summary> */
        public static Option<ProbeContext, ProbeAction, NoSubject> Option(string id, float weight = 1f, int tier = 0) =>
            new(id, new ProbeAction(id)) { Weight = weight, Tier = tier };

        /** <summary>A fallback option.</summary> */
        public static Option<ProbeContext, ProbeAction, NoSubject> Fallback(string id)
        {
            var option = Option(id);
            option.IsFallback = true;
            return option;
        }

        /** <summary>An option nesting a reasoner.</summary> */
        public static Option<ProbeContext, ProbeAction, NoSubject> Parent(string id,
            Reasoner<ProbeContext, ProbeAction, NoSubject> child) => new(id) { Child = child };

        /** <summary>A reasoner of these options.</summary> */
        public static Reasoner<ProbeContext, ProbeAction> Reasoner(
            params Option<ProbeContext, ProbeAction, NoSubject>[] options)
        {
            var reasoner = new Reasoner<ProbeContext, ProbeAction>();
            reasoner.Options.AddRange(options);
            return reasoner;
        }

        /** <summary>A memory that records, on the clock given.</summary> */
        public static AgentMemory Memory(IClock clock = null)
        {
            var memory = new AgentMemory(clock ?? new ManualClock());
            memory.Log.Recording = true;
            return memory;
        }

        /** <summary>Commits one use of an id.</summary> */
        public static void Use(AgentMemory memory, string id) =>
            memory.Commit(Reasoner(Option(id)).Decide(new ProbeContext(), memory, new ScriptedRandom()));

        /** <summary>How the newest record judged an id.</summary> */
        public static CandidateRecord Judged(AgentMemory memory, string id)
        {
            var found = memory.Log[0].Candidates.FirstOrDefault(candidate => candidate.OptionId == id);
            Assert.That(found, Is.Not.Null, $"The record has no candidate '{id}'.");
            return found;
        }

        /** <summary>Why an option alone would be dropped now.</summary> */
        public static DropReason DropOf(Option<ProbeContext, ProbeAction, NoSubject> option, AgentMemory memory,
            ProbeContext context = null)
        {
            Reasoner(option).Decide(context ?? new ProbeContext(), memory, new ScriptedRandom());
            return Judged(memory, option.Id).Drop;
        }

        #endregion
    }
}
