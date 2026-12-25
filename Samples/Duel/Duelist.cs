using Object = UnityEngine.Object;

namespace UtilityAI.Samples
{
    /**
     * <summary>An agent acting in rounds. An opener sits a tier up and is used once; after it, the rival is rolled first
     * (by threat) and then what to do to them. It names its seed, so a logged duel can be played again.</summary>
     */
    public sealed class Duelist : IDecisionLogSource, IDescribedLogSource
    {
        #region Private Fields

        private readonly IRandom _random;
        private readonly Reasoner<DuelContext, SampleAction, Rival> _reasoner = Build();

        #endregion

        #region Properties

        /** <summary>What the duelist sees.</summary> */
        public DuelContext Context { get; } = new();

        /** <summary>Its history.</summary> */
        public AgentMemory Memory { get; } = new();

        /** <summary>The name in the decision window.</summary> */
        public string Name => "Duelist";

        /** <summary>The decisions.</summary> */
        public DecisionLog Log => Memory.Log;

        /** <summary>No scene object.</summary> */
        public Object Target => null;

        /** <summary>The seed of its rolls.</summary> */
        public string Description { get; }

        #endregion

        #region Public API

        /** <summary>A duelist rolling from this seed.</summary> */
        public Duelist(int seed)
        {
            _random = new SeededRandom(seed);
            Description = "Seed " + seed;
        }

        /** <summary>Takes a round: chooses, remembers, and says what and against whom.</summary> */
        public (string, Rival) Act()
        {
            var decision = _reasoner.Decide(Context, Memory, _random);
            Memory.Commit(decision);
            return (decision.Action?.Name, decision.HasSubject ? decision.Subject : null);
        }

        #endregion

        #region Helpers

        private static Reasoner<DuelContext, SampleAction, Rival> Build()
        {
            var opener = new Option<DuelContext, SampleAction, Rival>("salute", new SampleAction("Salute"))
                { Label = "Salute", Tier = 1 };
            opener.Limits.PerLifetime = 1;

            var strike = new Option<DuelContext, SampleAction, Rival>("strike", new SampleAction("Strike"))
                { Label = "Strike", Subjects = new RivalsStanding() };

            var finish = new Option<DuelContext, SampleAction, Rival>("finish", new SampleAction("Finish"))
                { Label = "Finish", Subjects = new RivalsStanding(), Gate = new SubjectIsWeak(), Weight = 3f };

            var rest = new Option<DuelContext, SampleAction, Rival>("rest", new SampleAction("Rest"))
                { Label = "Rest", IsFallback = true };

            var reasoner = new Reasoner<DuelContext, SampleAction, Rival>
            {
                Order = ChoiceOrder.SubjectFirst,
                SubjectWeight = new ThreatWorth()
            };
            reasoner.Options.Add(opener);
            reasoner.Options.Add(strike);
            reasoner.Options.Add(finish);
            reasoner.Options.Add(rest);
            return reasoner;
        }

        #endregion
    }
}
