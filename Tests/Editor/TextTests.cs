using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UtilityAI.Tests;

namespace UtilityAI.EditorTools.Tests
{
    /** <summary>Headlines, id choices and curve samples.</summary> */
    public sealed class TextTests
    {
        #region Public API

        [Test]
        public void AHeadline_NamesTheOptionItsTierWeightAndGate()
        {
            var option = Probe.Option("first", 2.5f, 3);

            var plain = OptionText.Headline(option);
            option.Gate = new Fact("on");
            var gated = OptionText.Headline(option);

            Assert.That(plain, Does.StartWith("first").And.Contain("Tier 3").And.Contain("Weight 2.5"));
            Assert.That(plain, Does.Not.Contain("When"), "No gate, no When.");
            Assert.That(gated, Does.Contain("When Fact"), "A gate without a summary is named by its type.");
        }

        [Test]
        public void IdChoices_ListNestedIdsByPath()
        {
            var reasoner = Probe.Reasoner(Probe.Option("a"), Probe.Parent("p", Probe.Reasoner(Probe.Option("c"))));

            var ids = IdChoices.For(reasoner).Select(choice => choice.Id);

            Assert.That(ids, Is.EqualTo(new[] { "a", "p", "p/c" }));
        }

        [Test]
        public void CurveSamples_MatchTheConsideration()
        {
            var consideration = new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(0f), 2f, 6f,
                new PowerCurve(2f));

            var samples = CurveSamples.Of(consideration, 13);

            Assert.That(samples.From, Is.LessThanOrEqualTo(2f));
            Assert.That(samples.To, Is.GreaterThanOrEqualTo(6f), "The range is inside the plot.");
            for (var i = 0; i < samples.Factors.Length; i++)
            {
                var reading = Mathf.Lerp(samples.From, samples.To, i / 12f);
                var live = new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(reading), 2f, 6f,
                    new PowerCurve(2f)).Evaluate(new ProbeContext(), OptionHistory.Never);
                Assert.That(samples.Factors[i], Is.EqualTo(live).Within(1e-5f), $"Sample {i} at reading {reading}.");
            }
        }

        [Test]
        public void CurveSamples_OfABlankCurveAreOne()
        {
            var consideration = new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(0f),
                new CustomCurve(new AnimationCurve()));

            Assert.That(CurveSamples.Of(consideration).Factors, Is.All.EqualTo(1f));
        }

        #endregion
    }
}
