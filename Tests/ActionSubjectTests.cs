using System.Linq;
using NUnit.Framework;

namespace UtilityAI.Tests
{
    /** <summary>Subjects given by an option's action.</summary> */
    public sealed class ActionSubjectTests
    {
        private const float Tolerance = 1e-5f;

        #region Public API

        [Test]
        public void AnActionsSubjects_BecomeCandidates_WeighedByItsWorth()
        {
            var hit = Targets.Option("hit");
            hit.SubjectStep = SubjectStep.Proportional;
            var memory = Decide(Rows(ChoiceOrder.OptionFirst, hit));

            Assert.That(Targets.Odds(memory, "hit", "a"), Is.EqualTo(0.25f).Within(Tolerance));
            Assert.That(Targets.Odds(memory, "hit", "b"), Is.EqualTo(0.75f).Within(Tolerance));
        }

        [Test]
        public void AnActionThatTakesNone_IsSubjectless()
        {
            var memory = Decide(Rows(ChoiceOrder.OptionFirst, Targets.Option("hit"), Targets.Option("self")));

            var self = memory.Log[0].Candidates.Single(candidate => candidate.OptionId == "self");
            Assert.That(self.SubjectLabel, Is.Null);
            Assert.That(self.Drop, Is.EqualTo(DropReason.None));
            Assert.That(self.Odds, Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void AnActionWithNoSubjectNow_IsDropped()
        {
            var reasoner = Targets.Reasoner(ChoiceOrder.OptionFirst, Targets.Option("hit"));
            reasoner.ActionSubjects = new RowSubjects("self");

            var memory = Decide(reasoner);

            Assert.That(Probe.Judged(memory, "hit").Drop, Is.EqualTo(DropReason.NoSubject));
        }

        [Test]
        public void AnOptionsOwnSource_Wins()
        {
            var hit = Targets.Option("hit", 1f, new ProbeSubject("c"));
            var reasoner = Rows(ChoiceOrder.OptionFirst, hit);

            var memory = Decide(reasoner);

            Assert.That(memory.Log[0].Candidates.Select(candidate => candidate.SubjectLabel), Is.EqualTo(new[] { "c" }));
            Assert.That(((RowSubjects)reasoner.ActionSubjects).Asked, Is.Empty);
        }

        [Test]
        public void AnOptionsOwnWorth_WinsOverTheActions()
        {
            var hit = Targets.Option("hit");
            hit.SubjectStep = SubjectStep.Proportional;
            hit.SubjectWeight = new FixedWorth(2f);

            var memory = Decide(Rows(ChoiceOrder.OptionFirst, hit));

            Assert.That(Targets.Odds(memory, "hit", "a"), Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void SubjectFirst_RollsThePoolFromThem_ByTheReasonersWorth()
        {
            var memory = Decide(Rows(ChoiceOrder.SubjectFirst, Targets.Option("hit"), Targets.Option("self")));

            var pool = memory.Log[0].Subjects;
            Assert.That(pool.Select(subject => subject.Label), Is.EqualTo(new[] { "a", "b" }));
            Assert.That(pool[0].Odds, Is.EqualTo(0.75f).Within(Tolerance));
            Assert.That(pool[1].Odds, Is.EqualTo(0.25f).Within(Tolerance));
            Assert.That(Targets.Odds(memory, "self"), Is.EqualTo(0.5f).Within(Tolerance), "Subjectless options join.");
        }

        [Test]
        public void AnOptionWithAChild_IsNotAsked()
        {
            var parent = new Option<ProbeContext, ProbeAction, ProbeSubject>("parent", new ProbeAction("parent"))
                { Child = Targets.Reasoner(ChoiceOrder.OptionFirst, Targets.Option("inner")) };
            var reasoner = Rows(ChoiceOrder.OptionFirst, parent);

            Decide(reasoner);

            Assert.That(((RowSubjects)reasoner.ActionSubjects).Asked, Is.Empty);
        }

        #endregion

        #region Helpers

        private static Reasoner<ProbeContext, ProbeAction, ProbeSubject> Rows(ChoiceOrder order,
            params Option<ProbeContext, ProbeAction, ProbeSubject>[] options)
        {
            var reasoner = Targets.Reasoner(order, options);
            reasoner.ActionSubjects = new RowSubjects("self", new ProbeSubject("a", 3f, 1f), new ProbeSubject("b", 1f, 3f));
            return reasoner;
        }

        private static AgentMemory Decide(Reasoner<ProbeContext, ProbeAction, ProbeSubject> reasoner)
        {
            var memory = Probe.Memory();
            reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f, 0f));
            return memory;
        }

        #endregion
    }
}
