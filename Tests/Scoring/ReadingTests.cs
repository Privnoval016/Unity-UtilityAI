using NUnit.Framework;

namespace UtilityAI.Tests
{
    /** <summary>Each shipped reading, from a memory's history.</summary> */
    public sealed class ReadingTests
    {
        #region Public API

        [Test]
        public void NeverChosen_ReadsAsPastAnyTop()
        {
            var history = Probe.Memory().HistoryOf("a");

            Assert.That(Read(new TimesChosen<ProbeContext>(), history), Is.Zero);
            Assert.That(Read(new DecisionsSinceChosen<ProbeContext>(), history), Is.EqualTo(float.PositiveInfinity));
            Assert.That(Read(new SecondsSinceChosen<ProbeContext>(), history), Is.EqualTo(float.PositiveInfinity));
            var consideration = new CurveConsideration<ProbeContext>(new SecondsSinceChosen<ProbeContext>());
            Assert.That(consideration.Evaluate(new ProbeContext(), history), Is.EqualTo(1f), "The range's top.");
        }

        [Test]
        public void HistoryReadings_FollowTheMemory()
        {
            var clock = new ManualClock();
            var memory = Probe.Memory(clock);
            Probe.Use(memory, "a");
            Assert.That(Read(new DecisionsSinceChosen<ProbeContext>(), memory.HistoryOf("a")), Is.Zero, "Just chosen.");

            Probe.Use(memory, "a");
            memory.CommitNothing();
            memory.CommitNothing();
            clock.Now = 7d;

            var history = memory.HistoryOf("a");
            Assert.That(Read(new TimesChosen<ProbeContext>(), history), Is.EqualTo(2f));
            Assert.That(Read(new DecisionsSinceChosen<ProbeContext>(), history), Is.EqualTo(2f));
            Assert.That(Read(new SecondsSinceChosen<ProbeContext>(), history), Is.EqualTo(7f).Within(1e-4f));
        }

        [Test]
        public void AReadingSeesItsOwnOption()
        {
            var fresh = Probe.Option("fresh");
            var used = Probe.Option("used");
            foreach (var option in new[] { fresh, used })
                option.Considerations.Add(
                    new CurveConsideration<ProbeContext>(new TimesChosen<ProbeContext>(), 0f, 4f, new LinearCurve { Inverted = true }));
            var memory = Probe.Memory();
            Probe.Use(memory, "used");

            Probe.Reasoner(fresh, used).Decide(new ProbeContext(), memory, new ScriptedRandom(0f));

            Assert.That(Probe.Judged(memory, "fresh").Factor, Is.EqualTo(1f));
            Assert.That(Probe.Judged(memory, "used").Factor, Is.EqualTo(0.75f).Within(1e-5f));
        }

        [Test]
        public void AConstant_ReadsItsValue()
        {
            Assert.That(Read(new ConstantReading<ProbeContext>(3.5f), OptionHistory.Never), Is.EqualTo(3.5f));
        }

        #endregion

        #region Helpers

        private static float Read(IReading<ProbeContext> reading, OptionHistory history) =>
            reading.Read(new ProbeContext(), history);

        #endregion
    }
}
