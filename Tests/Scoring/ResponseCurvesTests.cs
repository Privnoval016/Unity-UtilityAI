using NUnit.Framework;

namespace UtilityAI.Tests
{
    /** <summary>A value read through a range and a curve.</summary> */
    public sealed class ResponseCurvesTests
    {
        #region Public API

        [Test]
        public void AValue_IsPlacedInItsRange_ThenShaped()
        {
            var curve = new LinearCurve();

            Assert.That(curve.At(15f, 10f, 20f), Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(curve.At(15f, 20f, 10f), Is.EqualTo(0.5f).Within(1e-5f), "A backwards range is swapped.");
            Assert.That(curve.At(30f, 10f, 20f), Is.EqualTo(1f));
            Assert.That(((IResponseCurve)null).At(12f, 10f, 20f), Is.EqualTo(0.2f).Within(1e-5f), "No curve is linear.");
            Assert.That(curve.At(float.NaN, 10f, 20f), Is.NaN);
        }

        #endregion
    }
}
