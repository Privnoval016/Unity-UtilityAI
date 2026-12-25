using System.Text.RegularExpressions;
using Extensions.Testing;
using NUnit.Framework;
using UnityEngine;

namespace UtilityAI.Tests
{
    /** <summary>Each curve's shape at its ends and middle.</summary> */
    public sealed class CurveTests
    {
        private const float Tolerance = 1e-5f;

        #region Public API

        [Test]
        public void Linear_IsThePosition()
        {
            var curve = new LinearCurve();

            foreach (var position in new[] { 0f, 0.5f, 1f })
                Assert.That(curve.Evaluate(position), Is.EqualTo(position).Within(Tolerance), "Linear is the position.");
            Assert.That(curve.Evaluate(-2f), Is.Zero, "Before the range reads as its start.");
            Assert.That(curve.Evaluate(3f), Is.EqualTo(1f), "After the range reads as its end.");
        }

        [Test]
        public void Power_RisesLateAboveOneAndEarlyBelow()
        {
            var late = new PowerCurve(2f);
            var early = new PowerCurve(0.5f);

            Assert.That(late.Evaluate(0f), Is.Zero);
            Assert.That(late.Evaluate(1f), Is.EqualTo(1f));
            Assert.That(late.Evaluate(0.5f), Is.LessThan(0.5f), "A power above 1 rises late.");
            Assert.That(early.Evaluate(0.5f), Is.GreaterThan(0.5f), "A power below 1 rises early.");
        }

        [Test]
        public void Logistic_IsAHalfAtItsMidpointAndRises()
        {
            var curve = new LogisticCurve(0.3f, 12f);

            Assert.That(curve.Evaluate(0.3f), Is.EqualTo(0.5f).Within(Tolerance), "A half at the midpoint.");
            Assert.That(curve.Evaluate(0f), Is.InRange(0f, 0.5f));
            Assert.That(curve.Evaluate(1f), Is.InRange(0.5f, 1f));
            AssertRises(curve);
        }

        [Test]
        public void Step_TurnsAtItsEdge()
        {
            var curve = new StepCurve(0.4f);

            Assert.That(curve.Evaluate(0.399f), Is.Zero, "0 below the edge.");
            Assert.That(curve.Evaluate(0.4f), Is.EqualTo(1f), "1 at the edge.");
            Assert.That(curve.Evaluate(1f), Is.EqualTo(1f));
        }

        [Test]
        public void Inverted_IsOneMinusTheShape()
        {
            var plain = new PowerCurve(2f);
            var inverted = new PowerCurve(2f) { Inverted = true };

            foreach (var position in new[] { 0f, 0.5f, 1f })
                Assert.That(inverted.Evaluate(position), Is.EqualTo(1f - plain.Evaluate(position)).Within(Tolerance));
        }

        [Test]
        public void Custom_StartsAsOneAndIsClamped()
        {
            foreach (var position in new[] { 0f, 0.5f, 1f })
                Assert.That(new CustomCurve().Evaluate(position), Is.EqualTo(1f), "A new custom curve is 1.");

            var wide = new CustomCurve(AnimationCurve.Linear(0f, -1f, 1f, 2f));
            Assert.That(wide.Evaluate(0f), Is.Zero, "Clamped below.");
            Assert.That(wide.Evaluate(0.5f), Is.EqualTo(0.5f).Within(Tolerance), "Drawn values are followed.");
            Assert.That(wide.Evaluate(1f), Is.EqualTo(1f), "Clamped above.");
        }

        [Test]
        public void Custom_WithNoKeysReadsAsOneAndWarnsOnce()
        {
            var curve = new CustomCurve(new AnimationCurve());
            using var logs = ExpectedLogs.Warning(new Regex("no keys"));

            Assert.That(curve.Evaluate(0.2f), Is.EqualTo(1f));
            Assert.That(curve.Evaluate(0.8f), Is.EqualTo(1f));
            Assert.That(logs.Count, Is.EqualTo(1), "Warned once.");
        }

        #endregion

        #region Helpers

        private static void AssertRises(IResponseCurve curve)
        {
            var last = curve.Evaluate(0f);
            for (var i = 1; i <= 20; i++)
            {
                var next = curve.Evaluate(i / 20f);
                Assert.That(next, Is.GreaterThanOrEqualTo(last), $"The curve falls at {i / 20f}.");
                last = next;
            }
        }

        #endregion
    }
}
