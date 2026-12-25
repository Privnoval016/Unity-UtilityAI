using System.Linq;
using NUnit.Framework;

namespace UtilityAI.Tests
{
    /** <summary>Options with subjects, under each order.</summary> */
    public sealed class SubjectTests
    {
        private const float Tolerance = 1e-5f;

        #region Public API

        [Test]
        public void OptionFirst_BestAndProportional()
        {
            var option = Targets.Option("hit", 1f, new ProbeSubject("a", 1f), new ProbeSubject("b", 3f));
            var reasoner = Targets.Reasoner(ChoiceOrder.OptionFirst, option);
            var memory = Probe.Memory();

            var best = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom());
            Assert.That(best.HasSubject, Is.True);
            Assert.That(best.Subject.Label, Is.EqualTo("b"), "Best takes the highest worth times factor, with no draw.");

            option.SubjectStep = SubjectStep.Proportional;
            var low = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0.2f));
            var high = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0.3f));
            Assert.That(low.Subject.Label, Is.EqualTo("a"), "A quarter of the roll is a's.");
            Assert.That(high.Subject.Label, Is.EqualTo("b"));
            Assert.That(Targets.Odds(memory, "hit", "a"), Is.EqualTo(0.25f).Within(Tolerance));
        }

        [Test]
        public void OptionFirst_TiesAreRolled()
        {
            var reasoner = Targets.Reasoner(ChoiceOrder.OptionFirst,
                Targets.Option("hit", 1f, new ProbeSubject("a"), new ProbeSubject("b")));
            var memory = Probe.Memory();

            var first = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f));
            var last = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(1f));

            Assert.That(first.Subject.Label, Is.EqualTo("a"));
            Assert.That(last.Subject.Label, Is.EqualTo("b"));
            Assert.That(memory.Log[0].Draws.Single().Purpose, Is.EqualTo(DrawPurpose.Subject));
        }

        [Test]
        public void OptionSubjectWorth_OverridesTheReasoners()
        {
            var option = Targets.Option("hit", 1f, new ProbeSubject("a", 1f), new ProbeSubject("b", 3f));
            option.SubjectStep = SubjectStep.Proportional;
            option.SubjectWeight = new FixedWorth(2f);
            var memory = Probe.Memory();

            Targets.Reasoner(ChoiceOrder.OptionFirst, option).Decide(new ProbeContext(), memory, new ScriptedRandom(0f));

            Assert.That(Targets.Odds(memory, "hit", "a"), Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void SubjectFirst_PoolIsTheTopTiersReachable()
        {
            var high = Targets.Option("high", 1f, new ProbeSubject("a"), new ProbeSubject("b", 3f));
            high.Tier = 1;
            var low = Targets.Option("low", 1f, new ProbeSubject("c", 100f));
            var reasoner = Targets.Reasoner(ChoiceOrder.SubjectFirst, low, high);
            var memory = Probe.Memory();

            var decision = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f));

            Assert.That(decision.Subject.Label, Is.EqualTo("a"));
            var table = memory.Log[0].Subjects;
            Assert.That(table.Select(row => row.Label), Is.EqualTo(new[] { "a", "b" }), "Only the top tier's subjects.");
            Assert.That(table.Select(row => row.Odds), Is.EqualTo(new[] { 0.25f, 0.75f }), "Rolled by worth.");
            Assert.That(Targets.Odds(memory, "low"), Is.Zero);

            high.Gate = new SubjectSeen("b");
            var only = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom());
            Assert.That(only.Subject.Label, Is.EqualTo("b"), "A gated-off subject leaves the pool; one needs no draw.");
        }

        [Test]
        public void SubjectFirst_NoReroll()
        {
            var reasoner = Targets.Reasoner(ChoiceOrder.SubjectFirst,
                Targets.Option("weak", 0.001f, new ProbeSubject("a")),
                Targets.Option("strong", 1000f, new ProbeSubject("b")));
            var memory = Probe.Memory();

            var decision = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f));

            Assert.That(decision.OptionId, Is.EqualTo("weak"), "The rolled subject's options only.");
            Assert.That(memory.Log[0].Draws.Single().Purpose, Is.EqualTo(DrawPurpose.Subject));
            Assert.That(Targets.Odds(memory, "weak"), Is.EqualTo(0.5f).Within(Tolerance),
                "Odds follow the subject, not the weights.");
        }

        [Test]
        public void SubjectFirst_SubjectlessOptionsJoin()
        {
            var attack = Targets.Option("attack", 1f, new ProbeSubject("a"), new ProbeSubject("b"));
            var wait = Targets.Option("wait");
            var below = Targets.Option("below", 1000f);
            below.Tier = -1;
            var reasoner = Targets.Reasoner(ChoiceOrder.SubjectFirst, attack, wait, below);
            var memory = Probe.Memory();

            var decision = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f, 1f));

            Assert.That(decision.OptionId, Is.EqualTo("wait"), "A subjectless option of the tier joins the roll.");
            Assert.That(decision.HasSubject, Is.False);
            Assert.That(memory.Log[0].Draws.Select(draw => draw.Purpose),
                Is.EqualTo(new[] { DrawPurpose.Subject, DrawPurpose.Option }), "Subject, then option.");
            Assert.That(Targets.Odds(memory, "wait"), Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(Targets.Odds(memory, "attack", "a"), Is.EqualTo(0.25f).Within(Tolerance));
            Assert.That(Targets.Odds(memory, "below"), Is.Zero, "A lower tier does not join.");

            attack.Gate = new Fact("never");
            var alone = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom());
            Assert.That(alone.OptionId, Is.EqualTo("wait"), "An empty pool skips the subject roll.");
        }

        [TestCase(ChoiceOrder.OptionFirst)]
        [TestCase(ChoiceOrder.SubjectFirst)]
        [TestCase(ChoiceOrder.Together)]
        public void NoSubjectNow_IsDroppedNotSubjectless(ChoiceOrder order)
        {
            var bare = Targets.Option("bare", 100f);
            bare.Subjects = new NoneNow<ProbeSubject>();
            bare.Tier = 1;
            var memory = Probe.Memory();

            var decision = Targets.Reasoner(order, bare, Targets.Option("other"))
                .Decide(new ProbeContext(), memory, new ScriptedRandom());

            Assert.That(decision.OptionId, Is.EqualTo("other"), $"{order}: nothing to act on drops the option.");
            Assert.That(Probe.Judged(memory, "bare").Drop, Is.EqualTo(DropReason.NoSubject));
        }

        [Test]
        public void EqualSubjects_AreMerged()
        {
            var option = Targets.Option("hit", 1f, new ProbeSubject("a"), null, new ProbeSubject("a"));
            var memory = Probe.Memory();

            Targets.Reasoner(ChoiceOrder.Together, option).Decide(new ProbeContext(), memory, new ScriptedRandom());

            Assert.That(memory.Log[0].Candidates, Has.Count.EqualTo(1), "Equal subjects merge; null ones are skipped.");
        }

        [Test]
        public void Together_AddingNoBetterSubjectsKeepsOptionOdds()
        {
            var baseline = OddsOfFirst(new ProbeSubject("a", 1f, 0.5f));
            var more = OddsOfFirst(new ProbeSubject("a", 1f, 0.5f), new ProbeSubject("b", 9f, 0.5f),
                new ProbeSubject("c", 1f, 0.2f));
            var better = OddsOfFirst(new ProbeSubject("a", 1f, 0.5f), new ProbeSubject("d", 1f, 1f));

            Assert.That(more, Is.EqualTo(baseline).Within(Tolerance), "No better subject changes no option's odds.");
            Assert.That(better, Is.GreaterThan(baseline), "Control: a better subject does.");
        }

        [Test]
        public void Together_FactorsShapeTheSplit()
        {
            var option = Targets.Option("hit", 1f, new ProbeSubject("a"), new ProbeSubject("half", 1f, 0.5f),
                new ProbeSubject("worthy", 2f), new ProbeSubject("barred", 5f, 0f), new ProbeSubject("worthless", 0f));
            var memory = Probe.Memory();

            Targets.Reasoner(ChoiceOrder.Together, option).Decide(new ProbeContext(), memory, new ScriptedRandom(0f));

            Assert.That(Targets.Odds(memory, "hit", "a"), Is.EqualTo(1f / 3.5f).Within(Tolerance));
            Assert.That(Targets.Odds(memory, "hit", "half"), Is.EqualTo(0.5f / 3.5f).Within(Tolerance));
            Assert.That(Targets.Odds(memory, "hit", "worthy"), Is.EqualTo(2f / 3.5f).Within(Tolerance));
            Assert.That(Targets.Odds(memory, "hit", "barred"), Is.Zero);
            Assert.That(Targets.Odds(memory, "hit", "worthless"), Is.Zero);
            Assert.That(memory.Log[0].Subjects.Sum(row => row.Odds), Is.EqualTo(1f).Within(Tolerance));
        }

        [TestCase(ChoiceOrder.OptionFirst)]
        [TestCase(ChoiceOrder.Together)]
        public void AllWorthless_ShareEqually(ChoiceOrder order)
        {
            var option = Targets.Option("hit", 1f, new ProbeSubject("a", 0f), new ProbeSubject("b", 0f, 0.5f));
            option.SubjectStep = SubjectStep.Proportional;
            var memory = Probe.Memory();

            Targets.Reasoner(order, option).Decide(new ProbeContext(), memory, new ScriptedRandom(0f));

            Assert.That(Targets.Odds(memory, "hit", "a"), Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(Targets.Odds(memory, "hit", "b"), Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void SettingsWorkOnOptionMass()
        {
            var many = Targets.Option("many", 2f, new ProbeSubject("a"), new ProbeSubject("b"), new ProbeSubject("c"),
                new ProbeSubject("d"));
            var one = Targets.Option("one", 1.5f, new ProbeSubject("e"));
            var reasoner = Targets.Reasoner(ChoiceOrder.Together, many, one);
            reasoner.Selection.WithinTier = WithinTier.BestShare;
            reasoner.Selection.BestShare = 0.7f;
            var memory = Probe.Memory();

            reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f, 0f));

            Assert.That(Targets.Odds(memory, "one"), Is.EqualTo(1.5f / 3.5f).Within(Tolerance),
                "Cut by option mass, not by each pair's share.");

            reasoner.Selection.BestShare = 0.8f;
            reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f));
            Assert.That(Targets.Odds(memory, "one"), Is.Zero, "Control: a mass under the share is cut.");
        }

        [Test]
        public void ContextSubjectIsRestored()
        {
            var outer = new ProbeSubject("outer");
            var context = new ProbeContext { Subject = outer };
            var own = new SubjectSeen();
            var follow = new SubjectSeen();
            var after = new SubjectSeen();
            var targeted = Targets.Option("targeted", 1f, new ProbeSubject("inner"));
            targeted.Gate = own;
            var plain = Targets.Option("plain");
            plain.Gate = follow;
            var parent = new Option<ProbeContext, ProbeAction, ProbeSubject>("parent")
            {
                Child = Targets.Reasoner(ChoiceOrder.OptionFirst, targeted, plain),
                Subjects = new SubjectList(new ProbeSubject("p"))
            };
            var last = Targets.Option("last");
            last.Gate = after;

            Targets.Reasoner(ChoiceOrder.OptionFirst, parent, last)
                .Decide(context, Probe.Memory(), new ScriptedRandom(0f, 0f));

            Assert.That(own.Seen, Is.EqualTo(new[] { "inner" }), "Set around its own candidate.");
            Assert.That(follow.Seen, Is.EqualTo(new[] { "p" }), "A nested subject is restored to the parent's.");
            Assert.That(after.Seen, Is.EqualTo(new[] { "outer" }), "Restored after the candidate.");
            Assert.That(context.Subject, Is.SameAs(outer), "Restored after the decision.");
        }

        [Test]
        public void ANestedChoice_IsJudgedPerSubject()
        {
            var gate = new SubjectSeen("b");
            var plain = Targets.Option("plain");
            plain.Gate = gate;
            var parent = new Option<ProbeContext, ProbeAction, ProbeSubject>("parent")
            {
                Child = Targets.Reasoner(ChoiceOrder.OptionFirst, plain),
                Subjects = new SubjectList(new ProbeSubject("a"), new ProbeSubject("b"))
            };
            var reasoner = Targets.Reasoner(ChoiceOrder.SubjectFirst, parent);
            var memory = Probe.Memory();

            var inherited = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom());

            Assert.That(inherited.Chain, Is.EqualTo(new[] { "parent", "parent/plain" }));
            Assert.That(inherited.Subject.Label, Is.EqualTo("b"), "A subjectless child keeps the parent's subject.");
            Assert.That(Targets.Odds(memory, "parent", "a"), Is.Zero, "Its child can do nothing on a.");

            parent.Child.Options[0] = Targets.Option("deep", 1f, new ProbeSubject("c"));
            var own = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f));
            Assert.That(own.Subject.Label, Is.EqualTo("c"), "A child's own subject wins.");
        }

        #endregion

        #region Helpers

        private static float OddsOfFirst(params ProbeSubject[] subjects)
        {
            var memory = Probe.Memory();
            Targets.Reasoner(ChoiceOrder.Together, Targets.Option("first", 1f, subjects),
                    Targets.Option("second", 1f, new ProbeSubject("z")))
                .Decide(new ProbeContext(), memory, new ScriptedRandom(0f, 0f));
            return Targets.Odds(memory, "first");
        }

        #endregion
    }
}
