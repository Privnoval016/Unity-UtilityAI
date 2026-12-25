using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Extensions.Testing;
using NUnit.Framework;
using UnityEngine;

namespace UtilityAI.Tests
{
    /** <summary>Determinism and what the log records.</summary> */
    public sealed class RecordTests
    {
        #region Public API

        [Test]
        public void SameDrawsSameDecision()
        {
            var first = Sequence(new SeededRandom(7));
            var again = Sequence(new SeededRandom(7));
            var other = Sequence(new SeededRandom(8));

            Assert.That(again, Is.EqualTo(first), "The same draws give the same decisions.");
            Assert.That(other, Is.Not.EqualTo(first), "Control: different draws differ.");
        }

        [Test]
        public void EveryDropReasonAppears()
        {
            var lifetime = Probe.Option("lifetime");
            lifetime.Limits.PerLifetime = 1;
            var commits = Probe.Option("commits");
            commits.Limits.CooldownCommits = 10;
            var seconds = Probe.Option("seconds");
            seconds.Limits.CooldownSeconds = 10f;
            var row = Probe.Option("row");
            row.Limits.MostInARow = 1;
            var only = Probe.Option("only");
            only.Limits.OnlyAfter.Add("nobody");
            var never = Probe.Option("never");
            never.Limits.NeverAfter.Add("row");
            var gated = Probe.Option("gated");
            gated.Gate = new Fact("never");
            var bare = Probe.Option("bare");
            bare.Subjects = new NoneNow<NoSubject>();
            var reasoner = Probe.Reasoner(bare, Probe.Option("disabled"), gated, lifetime, commits, seconds, row, only, never,
                Probe.Option("sound"),
                Probe.Option("zero", 0f), Probe.Option("nan", float.NaN), null,
                Probe.Parent("empty", Probe.Reasoner()));
            reasoner.Options.Add(Probe.Parent("self", reasoner));
            var deep = Probe.Reasoner(Probe.Option("leaf"));
            for (var i = 0; i < 8; i++) deep = Probe.Reasoner(Probe.Parent("level" + i, deep));
            var memory = Probe.Memory();
            foreach (var id in new[] { "lifetime", "commits", "seconds", "row" }) Probe.Use(memory, id);
            var settings = new DecisionSettings<ProbeContext, ProbeAction>();
            settings.Modifiers.Add(new Change("disabled", OptionModification.Disable));
            var seen = new HashSet<DropReason>();
            using (ExpectedLogs.Warning(new Regex("empty option entry")))
            using (ExpectedLogs.Warning(new Regex("reaches itself")))
            using (ExpectedLogs.Warning(new Regex("nest too deep")))
            {
                foreach (var subject in new[] { reasoner, deep })
                {
                    subject.Decide(new ProbeContext(), memory, new ScriptedRandom(), settings);
                    seen.UnionWith(memory.Log[0].Candidates.Select(candidate => candidate.Drop));
                }
            }

            var all = Enum.GetValues(typeof(DropReason)).Cast<DropReason>();
            Assert.That(seen, Is.EquivalentTo(all), "Every drop reason must be reachable and recorded.");
        }

        [Test]
        public void RecordsListEveryDraw()
        {
            var child = Probe.Reasoner(Probe.Option("c"), Probe.Option("d"));
            var reasoner = Probe.Reasoner(Probe.Option("a"), Probe.Parent("p", child));
            var memory = Probe.Memory();
            var random = new ScriptedRandom(0.9f, 0.1f);

            reasoner.Decide(new ProbeContext(), memory, random);

            var draws = memory.Log[0].Draws;
            Assert.That(random.Left, Is.Zero, "Both rolls are drawn.");
            Assert.That(draws.Select(draw => draw.Value), Is.EqualTo(new[] { 0.9f, 0.1f }), "In draw order.");
            Assert.That(draws.Select(draw => draw.Depth), Is.EqualTo(new[] { 1, 2 }), "Parent before child.");

            Probe.Reasoner(Probe.Option("alone")).Decide(new ProbeContext(), memory, new ScriptedRandom());
            Assert.That(memory.Log[0].Draws, Is.Empty, "One candidate needs no draw.");
        }

        [Test]
        public void ARecordStaysValidUntilTheRingWraps()
        {
            var memory = Probe.Memory();
            var context = new ProbeContext();
            var kept = Probe.Reasoner(Probe.Option("kept")).Decide(context, memory, new ScriptedRandom()).Record;
            var copy = kept.Copy();
            var later = Probe.Reasoner(Probe.Option("later"));

            for (var i = 0; i < DecisionLog.Capacity - 1; i++) later.Decide(context, memory, new ScriptedRandom());
            Assert.That(kept.ChosenId, Is.EqualTo("kept"), "Valid while the ring holds it.");
            Assert.That(memory.Log[DecisionLog.Capacity - 1], Is.SameAs(kept));

            later.Decide(context, memory, new ScriptedRandom());
            Assert.That(memory.Log.Count, Is.EqualTo(DecisionLog.Capacity));
            Assert.That(kept.ChosenId, Is.EqualTo("later"), "The wrapped ring reuses the record.");
            Assert.That(copy.ChosenId, Is.EqualTo("kept"), "A copy is kept.");
            Assert.That(copy.Candidates.Single().OptionId, Is.EqualTo("kept"));
        }

        [Test]
        public void ARecordKeepsEachOptionsGate()
        {
            var gated = Probe.Option("gated");
            gated.Gate = new Fact("never");
            var memory = Probe.Memory();

            Probe.Reasoner(gated, Probe.Option("open")).Decide(new ProbeContext(), memory, new ScriptedRandom());

            var gate = new AuthoredPart(gated.Gate);
            Assert.That(Probe.Judged(memory, "gated").Gate.SameAs(gate), Is.True);
            Assert.That(memory.Log[0].Copy().Candidates[0].Gate.SameAs(gate), Is.True, "A copy keeps it.");
            Assert.That(Probe.Judged(memory, "open").Gate.IsSet, Is.False, "An ungated option has none.");
        }

        #endregion

        #region Helpers

        private static List<string> Sequence(IRandom random)
        {
            var reasoner = Probe.Reasoner(Probe.Option("a"), Probe.Option("b"), Probe.Option("c"));
            var memory = Probe.Memory();
            var picks = new List<string>();
            for (var i = 0; i < 32; i++) picks.Add(reasoner.Decide(new ProbeContext(), memory, random).OptionId);
            return picks;
        }

        #endregion
    }
}
