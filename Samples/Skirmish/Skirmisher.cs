namespace UtilityAI.Samples
{
    /**
     * <summary>A real-time agent that thinks every frame or so. Its actions last: it keeps the best one (Top N 1), leans to
     * the running one (inertia), holds an attack for its commit time against equals, waits out a cooldown in seconds, and
     * drops everything for a block, which sits a tier higher.</summary>
     */
    public sealed class Skirmisher
    {
        #region Private Fields

        private readonly IRandom _random;
        private readonly Reasoner<SkirmishContext, SampleAction> _reasoner = Build();

        #endregion

        #region Properties

        /** <summary>What the skirmisher sees.</summary> */
        public SkirmishContext Context { get; } = new();

        /** <summary>Its history.</summary> */
        public AgentMemory Memory { get; }

        #endregion

        #region Public API

        /** <summary>A skirmisher with these rolls, on this clock.</summary> */
        public Skirmisher(IRandom random, IClock clock = null)
        {
            _random = random;
            Memory = new AgentMemory(clock);
        }

        /** <summary>Chooses again, and begins the choice unless it is already running.</summary> */
        public string Think()
        {
            var decision = _reasoner.Decide(Context, Memory, _random);
            Memory.Begin(decision);
            return decision.Action?.Name;
        }

        /** <summary>Call when the running action has played out.</summary> */
        public void Finish() => Memory.End();

        #endregion

        #region Helpers

        private static Reasoner<SkirmishContext, SampleAction> Build()
        {
            var attack = new Option<SkirmishContext, SampleAction, NoSubject>("attack", new SampleAction("Attack"))
                { Label = "Attack", Gate = new InReach(), Weight = 2f, CommitTime = 0.6f };
            attack.Limits.CooldownSeconds = 1.5f;
            attack.Limits.CooldownFrom = CooldownAnchor.End;

            var block = new Option<SkirmishContext, SampleAction, NoSubject>("block", new SampleAction("Block"))
                { Label = "Block", Gate = new IsThreatened(), Tier = 1 };

            var reposition = new Option<SkirmishContext, SampleAction, NoSubject>("reposition",
                new SampleAction("Reposition")) { Label = "Reposition" };
            reposition.Considerations.Add(new CurveConsideration<SkirmishContext>(new DistanceReading(), 0f, 6f));
            var circle = new Option<SkirmishContext, SampleAction, NoSubject>("circle", new SampleAction("Circle"))
                { Label = "Circle", IsFallback = true };

            var reasoner = new Reasoner<SkirmishContext, SampleAction>();
            reasoner.Selection.WithinTier = WithinTier.TopN;
            reasoner.Selection.TopN = 1;
            reasoner.Selection.Inertia = 1.25f;
            reasoner.Options.Add(attack);
            reasoner.Options.Add(block);
            reasoner.Options.Add(reposition);
            reasoner.Options.Add(circle);
            return reasoner;
        }

        #endregion
    }
}
