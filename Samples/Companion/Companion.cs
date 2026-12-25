namespace UtilityAI.Samples
{
    /**
     * <summary>A companion with nested goals: protect or gather, each its own choice of how. A goal with nothing usable
     * inside is dropped, and following is what is left.</summary>
     */
    public sealed class Companion
    {
        #region Private Fields

        private readonly IRandom _random;
        private readonly Reasoner<CompanionContext, SampleAction> _reasoner = Build();

        #endregion

        #region Properties

        /** <summary>What the companion knows.</summary> */
        public CompanionContext Context { get; } = new();

        /** <summary>Its history.</summary> */
        public AgentMemory Memory { get; } = new();

        #endregion

        #region Public API

        /** <summary>A companion with these rolls.</summary> */
        public Companion(IRandom random) => _random = random;

        /** <summary>Chooses, remembers, and gives the chosen ids from the goal down.</summary> */
        public OptionChain Act()
        {
            var decision = _reasoner.Decide(Context, Memory, _random);
            Memory.Commit(decision);
            return decision.Chain;
        }

        #endregion

        #region Helpers

        private static Option<CompanionContext, SampleAction, NoSubject> Deed(string id, string name) =>
            new(id, new SampleAction(name)) { Label = name };

        private static Reasoner<CompanionContext, SampleAction> Build()
        {
            var protect = new Reasoner<CompanionContext, SampleAction>();
            var heal = Deed("heal", "Heal");
            heal.Gate = new OwnerHurt();
            heal.Tier = 1;
            protect.Options.Add(heal);
            protect.Options.Add(Deed("guard", "Guard"));

            var gather = new Reasoner<CompanionContext, SampleAction>();
            var pick = Deed("pick", "Pick herbs");
            pick.Gate = new HerbsNearby();
            var mine = Deed("mine", "Mine ore");
            mine.Gate = new OreNearby();
            gather.Options.Add(pick);
            gather.Options.Add(mine);

            var reasoner = new Reasoner<CompanionContext, SampleAction>();
            reasoner.Options.Add(new Option<CompanionContext, SampleAction, NoSubject>("protect")
                { Label = "Protect", Gate = new OwnerInDanger(), Tier = 1, Child = protect });
            reasoner.Options.Add(new Option<CompanionContext, SampleAction, NoSubject>("gather")
                { Label = "Gather", Child = gather });
            var follow = Deed("follow", "Follow");
            follow.IsFallback = true;
            reasoner.Options.Add(follow);
            return reasoner;
        }

        #endregion
    }
}
