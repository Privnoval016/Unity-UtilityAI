using System.Linq;
using System.Text.RegularExpressions;
using Extensions.Testing;
using NUnit.Framework;
using UnityEngine;

namespace UtilityAI.Tests
{
    /** <summary>Factors on an option's weight and how they are recorded.</summary> */
    public sealed class ConsiderationTests
    {
        private const float Tolerance = 1e-5f;

        #region Public API

        [Test]
        public void ACurveConsideration_PlacesTheReadingInItsRange()
        {
            Assert.That(Factor(2f, 2f, 6f), Is.Zero, "The range's low end.");
            Assert.That(Factor(4f, 2f, 6f), Is.EqualTo(0.5f).Within(Tolerance), "Its middle.");
            Assert.That(Factor(6f, 2f, 6f), Is.EqualTo(1f), "Its high end.");
            Assert.That(Factor(-10f, 2f, 6f), Is.Zero, "Below it.");
            Assert.That(Factor(float.PositiveInfinity, 2f, 6f), Is.EqualTo(1f), "Past any top.");
        }

        [Test]
        public void ABackwardsRange_IsSwappedAndWarnedOnce()
        {
            var consideration = new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(3f), 6f, 2f);
            using var logs = ExpectedLogs.Warning(new Regex("backwards"));

            for (var i = 0; i < 2; i++)
                Assert.That(consideration.Evaluate(new ProbeContext(), OptionHistory.Never),
                    Is.EqualTo(0.25f).Within(Tolerance), "Read over 2 to 6.");
            Assert.That(logs.Count, Is.EqualTo(1), "Warned once.");
        }

        [TestCase(4.9f, 0f)]
        [TestCase(5f, 1f)]
        [TestCase(5.1f, 1f)]
        public void ARangeOfNoWidth_IsAStepAtItsValue(float reading, float expected)
        {
            using var logs = ExpectedLogs.Warning(new Regex("no width"));

            Assert.That(Factor(reading, 5f, 5f), Is.EqualTo(expected));
        }

        [Test]
        public void AConditionConsideration_GivesOneValueOrTheOther()
        {
            var consideration = new ConditionConsideration<ProbeContext>(new Fact("on"), 0.8f, 0.2f);
            var context = new ProbeContext();

            Assert.That(consideration.Evaluate(context, OptionHistory.Never), Is.EqualTo(0.2f));
            context.Facts.Add("on");
            Assert.That(consideration.Evaluate(context, OptionHistory.Never), Is.EqualTo(0.8f));
        }

        [Test]
        public void Factors_MultiplyAndAreRecorded()
        {
            var option = Probe.Option("a", 8f);
            var half = new ConditionConsideration<ProbeContext>(new Fact("on"), 1f, 0.5f) { Label = "half" };
            var quarter = new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(0.25f)) { Label = "quarter" };
            option.Considerations.Add(half);
            option.Considerations.Add(quarter);
            var memory = Probe.Memory();

            Probe.Reasoner(option, Probe.Option("b")).Decide(new ProbeContext(), memory, new ScriptedRandom(0f));

            var judged = Probe.Judged(memory, "a");
            Assert.That(judged.Factors.Select(factor => factor.Label), Is.EqualTo(new[] { "half", "quarter" }));
            Assert.That(judged.Factors.Select(factor => factor.Value), Is.EqualTo(new[] { 0.5f, 0.25f }));
            Assert.That(judged.Factor, Is.EqualTo(0.125f).Within(Tolerance), "Factors multiply.");
            Assert.That(judged.BaseWeight, Is.EqualTo(8f));
            Assert.That(judged.FinalWeight, Is.EqualTo(1f).Within(Tolerance));
            Assert.That(judged.Odds, Is.EqualTo(0.5f).Within(Tolerance), "The factored weight is rolled.");
            Assert.That(memory.Log[0].Copy().Candidates[0].Factors, Has.Count.EqualTo(2), "A copy keeps the factors.");
        }

        [TestCase(0f, DropReason.ZeroWeight)]
        [TestCase(float.NaN, DropReason.NonFiniteWeight)]
        public void AZeroOrBrokenFactor_DropsTheOption(float reading, DropReason expected)
        {
            var option = Probe.Option("a");
            option.Considerations.Add(
                new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(reading), 0f, 1f));

            Assert.That(Probe.DropOf(option, Probe.Memory()), Is.EqualTo(expected));
        }

        [Test]
        public void AnEmptyEntry_IsSkippedAndWarned()
        {
            var option = Probe.Option("a");
            option.Considerations.Add(null);
            var memory = Probe.Memory();
            using var logs = ExpectedLogs.Warning(new Regex("empty consideration"));

            var decision = Probe.Reasoner(option).Decide(new ProbeContext(), memory, new ScriptedRandom());

            Assert.That(decision.OptionId, Is.EqualTo("a"), "An empty entry changes nothing.");
            Assert.That(Probe.Judged(memory, "a").Factors.Single().Label, Is.EqualTo("Missing consideration"));
        }

        [Test]
        public void MissingParts_ReadAsOneAndAreWarned()
        {
            using var reading = ExpectedLogs.Warning(new Regex("no reading"));
            using var condition = ExpectedLogs.Warning(new Regex("no condition"));

            Assert.That(new CurveConsideration<ProbeContext>().Evaluate(new ProbeContext(), OptionHistory.Never),
                Is.EqualTo(1f));
            Assert.That(new ConditionConsideration<ProbeContext>().Evaluate(new ProbeContext(), OptionHistory.Never),
                Is.EqualTo(1f));
        }

        #endregion

        #region Helpers

        private static float Factor(float reading, float min, float max) =>
            new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(reading), min, max)
                .Evaluate(new ProbeContext(), OptionHistory.Never);

        #endregion
    }
}
