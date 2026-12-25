namespace UtilityAI.Samples
{
    /** <summary>A villager's day: needs and the hour weigh the choices, and things in reach offer more.</summary> */
    public sealed class Villager
    {
        #region Private Fields

        private readonly IRandom _random;
        private readonly Reasoner<DayContext, SampleAction> _reasoner = Build();

        #endregion

        #region Properties

        /** <summary>What the villager knows.</summary> */
        public DayContext Context { get; } = new();

        /** <summary>Its history.</summary> */
        public AgentMemory Memory { get; }

        #endregion

        #region Public API

        /** <summary>A villager with these rolls.</summary> */
        public Villager(IRandom random, AgentMemory memory = null)
        {
            _random = random;
            Memory = memory ?? new AgentMemory();
        }

        /** <summary>Chooses the next activity and remembers it.</summary> */
        public string Act()
        {
            var decision = _reasoner.Decide(Context, Memory, _random);
            Memory.Commit(decision);
            return decision.Action?.Name;
        }

        #endregion

        #region Helpers

        private static Reasoner<DayContext, SampleAction> Build()
        {
            var reasoner = new Reasoner<DayContext, SampleAction>();
            reasoner.Options.Add(new Option<DayContext, SampleAction, NoSubject>("work", new SampleAction("Work"))
                { Label = "Work", Gate = new IsDaytime(), Weight = 0.6f });
            reasoner.Options.Add(new Option<DayContext, SampleAction, NoSubject>("wander", new SampleAction("Wander"))
                { Label = "Wander", IsFallback = true });
            reasoner.Sources.Add(new FridgeSource());
            reasoner.Sources.Add(new BedSource());
            return reasoner;
        }

        #endregion
    }
}
