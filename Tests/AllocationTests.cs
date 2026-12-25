using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace UtilityAI.Tests
{
    /** <summary>A warmed decision allocates nothing.</summary> */
    public sealed class AllocationTests
    {
        private const int Warm = DecisionLog.Capacity * 3;
        private const int Measured = 64;

        #region Public API

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(true, true)]
        public void TheSelectorAllocatesNothing(bool recording, bool fallsBack)
        {
            var reasoner = Build(fallsBack);
            var context = new ProbeContext();
            context.Facts.Add("on");
            var memory = Probe.Memory();
            memory.Log.Recording = recording;
            var random = new SeededRandom(3);
            var settings = new DecisionSettings<ProbeContext, ProbeAction>();
            settings.Modifiers.Add(new Change("a", OptionModification.Weight(2f)));
            if (fallsBack)
                foreach (var id in new[] { "b", "p", "s:x" })
                    settings.Modifiers.Add(new Change(id, OptionModification.Disable));
            Probe.Use(memory, "a");

            var expected = fallsBack ? DecisionKind.Fallback : DecisionKind.Chosen;
            for (var i = 0; i < Warm; i++) reasoner.Decide(context, memory, random, settings);
            Assert.That(reasoner.Decide(context, memory, random, settings).Kind, Is.EqualTo(expected));

            Assert.That(() => new byte[1024], Is.AllocatingGCMemory(), "Control: a deliberate allocation must be measured.");
            Assert.That(() =>
            {
                for (var i = 0; i < Measured; i++) reasoner.Decide(context, memory, random, settings);
            }, Is.Not.AllocatingGCMemory(), $"Recording {recording}, fallback {fallsBack}: a warmed decision allocated.");
        }

        [Test]
        public void AHeldDecisionAllocatesNothing()
        {
            var held = Probe.Option("held");
            held.CommitTime = 100f;
            var reasoner = Probe.Reasoner(Probe.Option("peer"), held);
            var context = new ProbeContext();
            var memory = Probe.Memory();
            var random = new SeededRandom(3);
            memory.Begin(Probe.Reasoner(held).Decide(context, memory, random));
            for (var i = 0; i < Warm; i++) reasoner.Decide(context, memory, random);
            Assert.That(reasoner.Decide(context, memory, random).OptionId, Is.EqualTo("held"));

            Assert.That(() =>
            {
                for (var i = 0; i < Measured; i++) reasoner.Decide(context, memory, random);
            }, Is.Not.AllocatingGCMemory(), "A held decision allocated.");
        }

        [TestCase(ChoiceOrder.OptionFirst, false)]
        [TestCase(ChoiceOrder.OptionFirst, true)]
        [TestCase(ChoiceOrder.SubjectFirst, false)]
        [TestCase(ChoiceOrder.SubjectFirst, true)]
        [TestCase(ChoiceOrder.Together, false)]
        [TestCase(ChoiceOrder.Together, true)]
        public void ADecisionWithSubjectsAllocatesNothing(ChoiceOrder order, bool recording)
        {
            var best = Targets.Option("best", 1f, new ProbeSubject("a"), new ProbeSubject("b", 2f));
            var spread = Targets.Option("spread", 1f, new ProbeSubject("a"), new ProbeSubject("c"), new ProbeSubject("c"));
            spread.SubjectStep = SubjectStep.Proportional;
            var nested = new Option<ProbeContext, ProbeAction, ProbeSubject>("nested")
            {
                Child = Targets.Reasoner(order, Targets.Option("inner", 1f, new ProbeSubject("d")),
                    Targets.Option("rest")),
                Subjects = new SubjectList(new ProbeSubject("a"), new ProbeSubject("b"))
            };
            var reasoner = Targets.Reasoner(order, best, spread, nested, Targets.Option("plain"));
            reasoner.Selection.WithinTier = WithinTier.BestShare;
            reasoner.ActionSubjects = new RowSubjects("none", new ProbeSubject("a"), new ProbeSubject("e"));
            var context = new ProbeContext();
            var memory = Probe.Memory();
            memory.Log.Recording = recording;
            var random = new SeededRandom(3);
            for (var i = 0; i < Warm * 4; i++) reasoner.Decide(context, memory, random);
            Assert.That(reasoner.Decide(context, memory, random).Kind, Is.EqualTo(DecisionKind.Chosen),
                "Control: something was chosen.");

            Assert.That(() => new byte[1024], Is.AllocatingGCMemory(), "Control: a deliberate allocation must be measured.");
            Assert.That(() =>
            {
                for (var i = 0; i < Measured; i++) reasoner.Decide(context, memory, random);
            }, Is.Not.AllocatingGCMemory(), $"{order}, recording {recording}: a warmed decision allocated.");
        }

        #endregion

        #region Helpers

        private static Reasoner<ProbeContext, ProbeAction> Build(bool fallsBack)
        {
            var a = Probe.Option("a");
            a.Gate = new Fact("on");
            a.TierBoosts.Add(new TierBoost<ProbeContext>(new Fact("off"), 1));
            a.Limits.CooldownSeconds = fallsBack ? 100f : 0f;
            var b = Probe.Option("b", 2f);
            b.Limits.NeverAfter.Add("nobody");
            b.Considerations.Add(new CurveConsideration<ProbeContext>(new SecondsSinceChosen<ProbeContext>()));
            b.Considerations.Add(new CurveConsideration<ProbeContext>(new TimesChosen<ProbeContext>(), new LogisticCurve()));
            b.Considerations.Add(new CurveConsideration<ProbeContext>(new DecisionsSinceChosen<ProbeContext>(), new CustomCurve()));
            b.Considerations.Add(new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(1f), new PowerCurve()));
            b.Considerations.Add(new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(1f), new StepCurve()));
            a.Considerations.Add(new ConditionConsideration<ProbeContext>(new Fact("on"), 1f, 0.5f));
            var child = Probe.Reasoner(Probe.Option("c"), Probe.Option("d"));
            var reasoner = Probe.Reasoner(a, b, Probe.Parent("p", child), Probe.Fallback("rest"));
            reasoner.Sources.Add(new ListSource("s", Probe.Option("x")));
            reasoner.Selection.WithinTier = WithinTier.TopN;
            reasoner.Selection.TopN = 3;
            reasoner.Selection.Inertia = 2f;
            return reasoner;
        }

        #endregion
    }
}
