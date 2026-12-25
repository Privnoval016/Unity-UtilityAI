using NUnit.Framework;

namespace UtilityAI.Tests
{
    /** <summary>What keeps a choice: inertia and commit time.</summary> */
    public sealed class HoldingTests
    {
        #region Public API

        [TestCase(1f, 0.5f)]
        [TestCase(3f, 0.75f)]
        public void Inertia_LeansTowardTheLastCommitted(float inertia, float expected)
        {
            var reasoner = Probe.Reasoner(Probe.Option("a"), Probe.Option("b"));
            reasoner.Selection.Inertia = inertia;
            var memory = Probe.Memory();
            Probe.Use(memory, "b");

            reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f));

            Assert.That(Probe.Judged(memory, "b").Odds, Is.EqualTo(expected).Within(1e-5f), $"Inertia {inertia}.");
            Assert.That(Probe.Judged(memory, "a").Inertia, Is.EqualTo(1f), "Only the last committed leans.");
        }

        [Test]
        public void Inertia_StaysWithinTheTierAndOnLiveCandidates()
        {
            var last = Probe.Option("last");
            var higher = Probe.Option("higher", 1f, 1);
            higher.Gate = new Fact("urgent");
            var reasoner = Probe.Reasoner(last, higher);
            reasoner.Selection.Inertia = 100f;
            var context = new ProbeContext();
            context.Facts.Add("urgent");
            var memory = Probe.Memory();
            Probe.Use(memory, "last");

            Assert.That(reasoner.Decide(context, memory, new ScriptedRandom()).OptionId, Is.EqualTo("higher"),
                "Inertia never beats a higher tier.");
            last.Gate = new Fact("never");
            context.Facts.Clear();
            Assert.That(reasoner.Decide(context, memory, new ScriptedRandom()).Kind, Is.EqualTo(DecisionKind.Nothing),
                "Inertia revives nothing.");
        }

        [Test]
        public void CommitTime_HoldsAgainstSameTierButNotHigher()
        {
            var held = Probe.Option("held");
            held.CommitTime = 5f;
            var higher = Probe.Option("higher", 1f, 1);
            higher.Gate = new Fact("urgent");
            var reasoner = Probe.Reasoner(Probe.Option("peer", 100f), held, higher);
            var clock = new ManualClock();
            var memory = Probe.Memory(clock);
            var context = new ProbeContext();
            memory.Begin(Probe.Reasoner(held).Decide(context, memory, new ScriptedRandom()));

            clock.Now = 4d;
            Assert.That(reasoner.Decide(context, memory, new ScriptedRandom()).OptionId, Is.EqualTo("held"),
                "Held against its own tier, with no draw.");
            Assert.That(Probe.Judged(memory, "held").Held, Is.True);
            context.Facts.Add("urgent");
            Assert.That(reasoner.Decide(context, memory, new ScriptedRandom()).OptionId, Is.EqualTo("higher"),
                "A higher tier breaks the hold.");
            context.Facts.Clear();
            clock.Now = 5d;
            Assert.That(reasoner.Decide(context, memory, new ScriptedRandom(0f)).OptionId, Is.EqualTo("peer"),
                "The time passed: rolled again.");
        }

        [Test]
        public void CommitTime_DoesNotHoldWhatIsNoLongerUsable()
        {
            var held = Probe.Option("held");
            held.CommitTime = 5f;
            var reasoner = Probe.Reasoner(Probe.Option("peer"), held);
            var memory = Probe.Memory();
            memory.Begin(Probe.Reasoner(held).Decide(new ProbeContext(), memory, new ScriptedRandom()));

            held.Gate = new Fact("never");

            Assert.That(reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom()).OptionId, Is.EqualTo("peer"));
        }

        [Test]
        public void CommitTime_OfANestedActionHoldsItsParents()
        {
            var inner = Probe.Option("inner");
            inner.CommitTime = 5f;
            var child = Probe.Reasoner(Probe.Option("other", 100f), inner);
            var parent = Probe.Parent("parent", child);
            var reasoner = Probe.Reasoner(Probe.Option("peer", 100f), parent);
            var clock = new ManualClock();
            var memory = Probe.Memory(clock);
            memory.Begin(Probe.Reasoner(Probe.Parent("parent", Probe.Reasoner(inner)))
                .Decide(new ProbeContext(), memory, new ScriptedRandom()));

            var during = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom());
            clock.Now = 5d;
            var after = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f, 0f));

            Assert.That(during.Chain, Is.EqualTo(new[] { "parent", "parent/inner" }), "The whole chain is held.");
            Assert.That(after.OptionId, Is.EqualTo("peer"), "Control: free once the time passes.");
        }

        [Test]
        public void Inertia_IsOnARunningOption_AndNotOnAForcedOne()
        {
            var reasoner = Probe.Reasoner(Probe.Option("a"), Probe.Option("b"));
            reasoner.Selection.Inertia = 2f;
            var memory = Probe.Memory();
            memory.Begin(Probe.Reasoner(Probe.Option("a")).Decide(new ProbeContext(), memory, new ScriptedRandom()));

            reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f));
            Assert.That(Probe.Judged(memory, "a").Inertia, Is.EqualTo(2f), "Control: running, it leans.");

            var settings = new DecisionSettings<ProbeContext, ProbeAction>();
            settings.Modifiers.Add(new Change("a", OptionModification.Force));
            reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(), settings);
            Assert.That(Probe.Judged(memory, "a").Inertia, Is.EqualTo(1f));
        }

        #endregion
    }
}
