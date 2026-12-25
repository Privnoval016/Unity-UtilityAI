using System.Collections.Generic;
using System.Text.RegularExpressions;
using Extensions.Testing;
using NUnit.Framework;

namespace UtilityAI.Tests
{
    /** <summary>Tiers, weights, the roll, the cuts and the per-call changes.</summary> */
    public sealed class SelectionTests
    {
        #region Public API

        [Test]
        public void NoOptions_GivesNothing()
        {
            var decision = Probe.Reasoner().Decide(new ProbeContext(), Probe.Memory(), new ScriptedRandom());

            Assert.That(decision.Kind, Is.EqualTo(DecisionKind.Nothing), "No options must give nothing.");
            Assert.That(decision.Action, Is.Null);
            Assert.That(decision.OptionId, Is.Null);
        }

        [Test]
        public void AllGatedOut_GivesTheFallback()
        {
            var gated = Probe.Option("gated");
            gated.Gate = new Fact("never");
            var fallback = Probe.Fallback("rest");
            fallback.Gate = new Fact("never");
            fallback.Weight = 0f;

            var decision = Probe.Reasoner(gated, fallback).Decide(new ProbeContext(), Probe.Memory(), new ScriptedRandom());

            Assert.That(decision.Kind, Is.EqualTo(DecisionKind.Fallback), "Nothing usable must give the fallback.");
            Assert.That(decision.OptionId, Is.EqualTo("rest"), "The fallback ignores its gate and weight.");
        }

        [Test]
        public void AHigherLiveTierAlwaysWins()
        {
            var reasoner = Probe.Reasoner(Probe.Option("heavy", 1000f), Probe.Option("urgent", 0.001f, 1));

            var decision = reasoner.Decide(new ProbeContext(), Probe.Memory(), new ScriptedRandom());

            Assert.That(decision.OptionId, Is.EqualTo("urgent"), "A higher tier wins whatever the weights.");
        }

        [Test]
        public void ADeadTierFallsThrough()
        {
            var gated = Probe.Option("gated", 1f, 2);
            gated.Gate = new Fact("never");
            var reasoner = Probe.Reasoner(gated, Probe.Option("zero", 0f, 1), Probe.Option("low"));

            var decision = reasoner.Decide(new ProbeContext(), Probe.Memory(), new ScriptedRandom());

            Assert.That(decision.OptionId, Is.EqualTo("low"), "A tier with nothing usable falls through.");
        }

        [Test]
        public void OddsFollowWeights()
        {
            var reasoner = Probe.Reasoner(Probe.Option("one", 1f), Probe.Option("three", 3f), Probe.Option("six", 6f));
            var picks = new Dictionary<string, int> { ["one"] = 0, ["three"] = 0, ["six"] = 0 };

            for (var i = 0; i < 10; i++)
                picks[reasoner.Decide(new ProbeContext(), Probe.Memory(), new ScriptedRandom((i + 0.5f) / 10f)).OptionId]++;

            Assert.That(new[] { picks["one"], picks["three"], picks["six"] }, Is.EqualTo(new[] { 1, 3, 6 }),
                "Picks over an even grid of rolls must be in proportion to weight.");
        }

        [Test]
        public void RollZeroAndOne_PickTheFirstAndLastPositive()
        {
            var reasoner = Probe.Reasoner(Probe.Option("none", 0f), Probe.Option("first"), Probe.Option("last"),
                Probe.Option("after", 0f));

            var low = reasoner.Decide(new ProbeContext(), Probe.Memory(), new ScriptedRandom(0f));
            var high = reasoner.Decide(new ProbeContext(), Probe.Memory(), new ScriptedRandom(1f));

            Assert.That(low.OptionId, Is.EqualTo("first"), "Roll 0 takes the first positive weight.");
            Assert.That(high.OptionId, Is.EqualTo("last"), "Roll 1 takes the last positive weight.");
        }

        [Test]
        public void BestShare_KeepsWithinTheShare()
        {
            var reasoner = Probe.Reasoner(Probe.Option("ten", 10f), Probe.Option("five", 5f), Probe.Option("four", 4f));
            reasoner.Selection.WithinTier = WithinTier.BestShare;
            reasoner.Selection.BestShare = 0.5f;
            var memory = Probe.Memory();

            reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f));

            Assert.That(Probe.Judged(memory, "ten").Odds, Is.EqualTo(10f / 15f).Within(1e-5f));
            Assert.That(Probe.Judged(memory, "five").Odds, Is.EqualTo(5f / 15f).Within(1e-5f),
                "A weight exactly at the share is kept.");
            Assert.That(Probe.Judged(memory, "four").Odds, Is.Zero, "A weight under the share is left out.");

            reasoner.Selection.BestShare = 1f;
            var only = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom());
            Assert.That(only.OptionId, Is.EqualTo("ten"), "A share of 1 keeps the best alone, with no draw.");
        }

        [Test]
        public void TopN_KeepsTiesAtTheCut()
        {
            var reasoner = Probe.Reasoner(Probe.Option("a", 5f), Probe.Option("b", 3f), Probe.Option("c", 3f),
                Probe.Option("d", 1f));
            reasoner.Selection.WithinTier = WithinTier.TopN;
            reasoner.Selection.TopN = 2;
            var memory = Probe.Memory();

            reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f));
            Assert.That(Probe.Judged(memory, "b").Odds, Is.GreaterThan(0f));
            Assert.That(Probe.Judged(memory, "c").Odds, Is.GreaterThan(0f), "A tie at the cut is kept.");
            Assert.That(Probe.Judged(memory, "d").Odds, Is.Zero, "Below the cut is left out.");

            foreach (var count in new[] { 0, 9 })
            {
                reasoner.Selection.TopN = count;
                reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f));
                Assert.That(Probe.Judged(memory, "d").Odds, Is.GreaterThan(0f), $"Top {count} keeps all.");
            }
        }

        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        [TestCase(float.NegativeInfinity)]
        public void NonFiniteWeights_CountAsZero(float weight)
        {
            var memory = Probe.Memory();
            var reasoner = Probe.Reasoner(Probe.Option("broken", weight), Probe.Option("sound"));

            var decision = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom());

            Assert.That(decision.OptionId, Is.EqualTo("sound"), "A non-finite weight drops its option.");
            Assert.That(Probe.Judged(memory, "broken").Drop, Is.EqualTo(DropReason.NonFiniteWeight));
            Assert.That(Probe.Judged(memory, "broken").FinalWeight, Is.Zero);
        }

        [Test]
        public void NegativeWeights_CountAsZero()
        {
            var memory = Probe.Memory();
            var reasoner = Probe.Reasoner(Probe.Option("negative", -5f), Probe.Option("sound"));

            var decision = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom());

            Assert.That(decision.OptionId, Is.EqualTo("sound"), "A negative weight drops its option.");
            Assert.That(Probe.Judged(memory, "negative").Drop, Is.EqualTo(DropReason.ZeroWeight));
            Assert.That(Probe.Judged(memory, "negative").FinalWeight, Is.Zero);
        }

        [Test]
        public void Modifiers_AreAppliedAndRecorded()
        {
            var gated = Probe.Option("gated");
            gated.Gate = new Fact("never");
            var reasoner = Probe.Reasoner(Probe.Option("a"), Probe.Option("b"), gated);
            var memory = Probe.Memory();
            var settings = new DecisionSettings<ProbeContext, ProbeAction>();
            settings.Modifiers.Add(new Change("b", OptionModification.Weight(3f)));

            reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f), settings);
            Assert.That(Probe.Judged(memory, "b").Odds, Is.EqualTo(0.75f).Within(1e-5f), "The weight is multiplied.");
            Assert.That(Probe.Judged(memory, "b").Modifiers, Has.Count.EqualTo(1), "The change is recorded.");
            Assert.That(Probe.Judged(memory, "a").Modifiers, Is.Empty, "An unchanged option records none.");

            settings.Modifiers.Clear();
            settings.Modifiers.Add(new Change("a", OptionModification.Tier(1)));
            var shifted = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(), settings);
            Assert.That(shifted.OptionId, Is.EqualTo("a"), "A tier shift raises the option.");

            settings.Modifiers.Clear();
            settings.Modifiers.Add(new Change("a", OptionModification.Disable));
            var disabled = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(), settings);
            Assert.That(disabled.OptionId, Is.EqualTo("b"), "A disabled option is dropped.");
            Assert.That(Probe.Judged(memory, "a").Drop, Is.EqualTo(DropReason.Disabled));

            settings.Modifiers.Clear();
            settings.Modifiers.Add(new Change("gated", OptionModification.Force));
            var forced = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(), settings);
            Assert.That(forced.OptionId, Is.EqualTo("gated"), "A forced option is chosen past its gate.");

            var withFallback = Probe.Reasoner(gated, Probe.Fallback("rest"));
            settings.Modifiers.Clear();
            Assert.That(withFallback.Decide(new ProbeContext(), memory, new ScriptedRandom(), settings).Kind,
                Is.EqualTo(DecisionKind.Fallback), "Control: the fallback answers when nothing else can.");
            settings.Modifiers.Add(new Change("rest", OptionModification.Disable));
            Assert.That(withFallback.Decide(new ProbeContext(), memory, new ScriptedRandom(), settings).Kind,
                Is.EqualTo(DecisionKind.Nothing), "A disabled fallback does not answer.");
        }

        [Test]
        public void TierBoosts_RaiseAnOption()
        {
            var boosted = Probe.Option("boosted");
            boosted.TierBoosts.Add(new TierBoost<ProbeContext>(new Fact("starving"), 1));
            var reasoner = Probe.Reasoner(Probe.Option("plain"), boosted);
            var context = new ProbeContext();
            var memory = Probe.Memory();

            var without = reasoner.Decide(context, memory, new ScriptedRandom(0f));
            context.Facts.Add("starving");
            var with = reasoner.Decide(context, memory, new ScriptedRandom());

            Assert.That(without.OptionId, Is.EqualTo("plain"), "Without the condition the tiers are level.");
            Assert.That(with.OptionId, Is.EqualTo("boosted"), "The boost raises the tier while it holds.");
            Assert.That(Probe.Judged(memory, "boosted").TierBoost, Is.EqualTo(1));
        }

        [Test]
        public void ForcingADisabledOption_DoesNothing()
        {
            var reasoner = Probe.Reasoner(Probe.Option("a"), Probe.Option("b"));
            var settings = new DecisionSettings<ProbeContext, ProbeAction>();
            settings.Modifiers.Add(new Change("a", OptionModification.Force));
            settings.Modifiers.Add(new Change("a", OptionModification.Disable));
            var memory = Probe.Memory();

            var decision = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(), settings);

            Assert.That(Probe.Judged(memory, "a").Drop, Is.EqualTo(DropReason.Disabled));
            Assert.That(decision.OptionId, Is.EqualTo("b"));
        }

        [Test]
        public void TwoHugeWeights_SplitEvenly()
        {
            var reasoner = Probe.Reasoner(Probe.Option("a", float.MaxValue), Probe.Option("b", float.MaxValue));
            var memory = Probe.Memory();

            reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f));

            Assert.That(Probe.Judged(memory, "a").Odds, Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(Probe.Judged(memory, "b").Odds, Is.EqualTo(0.5f).Within(1e-5f));
        }

        [Test]
        public void OfTwoFallbacks_TheFirstIsUsed()
        {
            var reasoner = Probe.Reasoner(Probe.Fallback("first"), Probe.Fallback("second"));
            var memory = Probe.Memory();

            using (ExpectedLogs.Warning(new Regex("more than one fallback")))
                Assert.That(reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom()).OptionId,
                    Is.EqualTo("first"));
        }

        #endregion
    }
}
