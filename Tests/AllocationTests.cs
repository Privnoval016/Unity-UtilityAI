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
            var child = Probe.Reasoner(Probe.Option("c"), Probe.Option("d"));
            var reasoner = Probe.Reasoner(a, b, Probe.Parent("p", child), Probe.Fallback("rest"));
            reasoner.Sources.Add(new ListSource("s", Probe.Option("x")));
            reasoner.Selection.WithinTier = WithinTier.TopN;
            reasoner.Selection.TopN = 3;
            return reasoner;
        }

        #endregion
    }
}
