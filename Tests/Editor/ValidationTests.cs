using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UtilityAI.Tests;

namespace UtilityAI.EditorTools.Tests
{
    /** <summary>Each finding, against made reasoners.</summary> */
    public sealed class ValidationTests
    {
        #region Public API

        [Test]
        public void ASoundReasoner_HasNoFindings()
        {
            var limited = Probe.Option("b");
            limited.Limits.NeverAfter.Add("a");

            Assert.That(ReasonerValidation.Validate(Probe.Reasoner(Probe.Option("a"), limited)), Is.Empty);
        }

        [Test]
        public void NothingUngatedAndNoFallback_IsFound()
        {
            var gated = Probe.Option("a");
            gated.Gate = new Fact("on");

            AssertFound(Probe.Reasoner(gated), "No fallback and nothing ungated");
            Assert.That(ReasonerValidation.Validate(Probe.Reasoner(gated, Probe.Fallback("rest"))), Is.Empty,
                "Control: a fallback answers.");
        }

        [Test]
        public void AShadowedOption_IsFound()
        {
            var high = Probe.Option("high", 1f, 1);
            AssertFound(Probe.Reasoner(Probe.Option("low"), high), "can never win");

            high.Gate = new Fact("on");
            Assert.That(ReasonerValidation.Validate(Probe.Reasoner(Probe.Option("low"), high)), Is.Empty,
                "Control: a gated higher option can be absent.");

            high.Gate = null;
            var boosted = Probe.Option("low");
            boosted.TierBoosts.Add(new TierBoost<ProbeContext> { Condition = new Fact("on"), Amount = 1 });
            Assert.That(ReasonerValidation.Validate(Probe.Reasoner(boosted, high)), Is.Empty,
                "Control: a boost can lift it level.");
        }

        [Test]
        public void TheOnlyOptionNeverTwice_IsFound()
        {
            var only = Probe.Option("a");
            only.Limits.MostInARow = 1;

            AssertFound(Probe.Reasoner(only), "Most In A Row 1");
        }

        [Test]
        public void IdFaults_AreFound()
        {
            var unknown = Probe.Option("b");
            unknown.Limits.OnlyAfter.Add("nobody");

            AssertFound(Probe.Reasoner(Probe.Option("a"), Probe.Option("a")), "same id");
            AssertFound(Probe.Reasoner(Probe.Option("a"), unknown), "names no option");
            AssertFound(Probe.Reasoner(Probe.Option(string.Empty)), "has no id");
        }

        [Test]
        public void TwoFallbacks_AreFound() =>
            AssertFound(Probe.Reasoner(Probe.Fallback("a"), Probe.Fallback("b")), "More than one fallback");

        [Test]
        public void ASharedInstance_IsFound()
        {
            var gate = new Fact("on");
            var first = Probe.Option("a");
            var second = Probe.Option("b");
            first.Gate = gate;
            second.Gate = gate;

            AssertFound(Probe.Reasoner(first, second, Probe.Option("c")), "same instance");
        }

        [Test]
        public void ChoosingBySubjectWithNone_IsFound()
        {
            var reasoner = Targets.Reasoner(ChoiceOrder.SubjectFirst, Targets.Option("a"));
            AssertFound(reasoner, "nothing gives one");

            reasoner.ActionSubjects = new RowSubjects("self");
            Assert.That(ReasonerValidation.Validate(reasoner), Is.Empty, "Control: subjects by action count.");
            reasoner.ActionSubjects = null;
            reasoner.Order = ChoiceOrder.OptionFirst;
            Assert.That(ReasonerValidation.Validate(reasoner), Is.Empty, "Control: Option First needs none.");
        }

        [Test]
        public void EmptyParts_AreFound()
        {
            var option = Probe.Option("a");
            option.Action = null;
            option.Considerations.Add(null);
            option.Considerations.Add(new CurveConsideration<ProbeContext>());
            option.Considerations.Add(new ConditionConsideration<ProbeContext>());
            option.TierBoosts.Add(new TierBoost<ProbeContext>());
            var reasoner = Probe.Reasoner(option, null);
            reasoner.Sources.Add(null);

            foreach (var text in new[]
                     {
                         "does nothing", "empty consideration 1", "with no reading", "with no condition",
                         "tier boost 1", "Option 2 is empty", "Source 1 is empty"
                     })
                AssertFound(reasoner, text);
        }

        [Test]
        public void RangeAndCurveFaults_AreFound()
        {
            var reading = new ConstantReading<ProbeContext>(1f);
            var option = Probe.Option("a");
            option.Considerations.Add(new CurveConsideration<ProbeContext>(reading, 5f, 1f));
            option.Considerations.Add(new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(1f), 2f, 2f));
            option.Considerations.Add(new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(1f),
                new CustomCurve(new AnimationCurve())));
            var reasoner = Probe.Reasoner(option);

            AssertFound(reasoner, "consideration 1 whose Min is above");
            AssertFound(reasoner, "consideration 2 whose Min equals");
            AssertFound(reasoner, "consideration 3 whose curve has no keys");
        }

        [Test]
        public void ChildFindings_CarryTheirPath()
        {
            var inner = Probe.Option("inner");
            inner.Action = null;
            var reasoner = Probe.Reasoner(Probe.Parent("outer", Probe.Reasoner(inner)));

            var found = ReasonerValidation.Validate(reasoner).Single(message => message.Text.Contains("does nothing"));

            Assert.That(found.Where, Is.EqualTo("outer/inner"));
        }

        [Test]
        public void ASelfReference_IsFound()
        {
            var reasoner = Probe.Reasoner(Probe.Option("a"));
            reasoner.Options.Add(Probe.Parent("again", reasoner));

            AssertFound(reasoner, "reaches itself");
        }

        #endregion

        #region Helpers

        private static void AssertFound(IAuthoredReasoner reasoner, string text)
        {
            var messages = ReasonerValidation.Validate(reasoner).Select(message => message.ToString()).ToList();
            Assert.That(messages, Has.Some.Contains(text), $"Expected a finding containing '{text}'.");
        }

        #endregion
    }
}
