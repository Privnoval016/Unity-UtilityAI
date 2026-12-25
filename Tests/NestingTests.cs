using System.Linq;
using System.Text.RegularExpressions;
using Extensions.Testing;
using NUnit.Framework;
using UnityEngine;

namespace UtilityAI.Tests
{
    /** <summary>Nested reasoners and option sources.</summary> */
    public sealed class NestingTests
    {
        #region Public API

        [Test]
        public void AnEmptyChild_DropsItsParent()
        {
            var inner = Probe.Option("inner");
            inner.Gate = new Fact("open");
            var parent = Probe.Parent("parent", Probe.Reasoner(inner));
            parent.Tier = 1;
            var reasoner = Probe.Reasoner(parent, Probe.Option("sibling"));
            var context = new ProbeContext();
            var memory = Probe.Memory();

            var shut = reasoner.Decide(context, memory, new ScriptedRandom());
            Assert.That(shut.OptionId, Is.EqualTo("sibling"), "A child with nothing usable drops its parent.");
            Assert.That(Probe.Judged(memory, "parent").Drop, Is.EqualTo(DropReason.EmptyChild));

            context.Facts.Add("open");
            var open = reasoner.Decide(context, memory, new ScriptedRandom());
            Assert.That(open.Action, Is.SameAs(inner.Action), "Control: a usable child is chosen through.");
        }

        [Test]
        public void SelfReference_IsReported()
        {
            var reasoner = Probe.Reasoner(Probe.Option("sibling"));
            reasoner.Options.Add(Probe.Parent("again", reasoner));
            var memory = Probe.Memory();
            Decision<ProbeAction, NoSubject> decision;
            using (ExpectedLogs.Warning(new Regex("reaches itself")))
                decision = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom());

            Assert.That(decision.OptionId, Is.EqualTo("sibling"), "The option that reaches back is dropped.");
            Assert.That(Probe.Judged(memory, "again").Drop, Is.EqualTo(DropReason.SelfReference));
        }

        [TestCase(8, DecisionKind.Chosen)]
        [TestCase(9, DecisionKind.Nothing)]
        public void Nesting_StopsAtEightReasoners(int reasoners, DecisionKind expected)
        {
            var reasoner = Probe.Reasoner(Probe.Option("leaf"));
            for (var i = 1; i < reasoners; i++) reasoner = Probe.Reasoner(Probe.Parent("level" + i, reasoner));

            Decision<ProbeAction, NoSubject> decision;
            using (expected == DecisionKind.Nothing ? ExpectedLogs.Warning(new Regex("nest too deep")) : null)
                decision = reasoner.Decide(new ProbeContext(), Probe.Memory(), new ScriptedRandom());

            Assert.That(decision.Kind, Is.EqualTo(expected), $"{reasoners} reasoners deep.");
        }

        [Test]
        public void TheChainCommitsAtOnce()
        {
            var first = Probe.Option("c");
            var follow = Probe.Option("d");
            follow.Limits.OnlyAfter.Add("c");
            var child = Probe.Reasoner(first, follow);
            var reasoner = Probe.Reasoner(Probe.Parent("p", child));
            var memory = Probe.Memory();

            var decision = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom());
            Assert.That(decision.Chain, Is.EqualTo(new[] { "p", "p/c" }), "Child ids sit under the parent's.");
            Assert.That(decision.OptionId, Is.EqualTo("p"));
            memory.Commit(decision);

            Assert.That(memory.Commits, Is.EqualTo(1), "The chain is one commit.");
            Assert.That(memory.TimesChosen("p"), Is.EqualTo(1));
            Assert.That(memory.TimesChosen("p/c"), Is.EqualTo(1));

            var named = Probe.Option("e");
            named.Limits.NeverAfter.Add("p/c");
            Assert.That(Probe.DropOf(named, memory), Is.EqualTo(DropReason.NeverAfter), "A parent limit names a path.");

            reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f));
            Assert.That(Probe.Judged(memory, "p/d").Drop, Is.EqualTo(DropReason.None),
                "A child's limit names its siblings.");
        }

        [Test]
        public void SourceOptions_FollowTheirOrderAndMergeById()
        {
            var first = Probe.Option("x");
            var reasoner = Probe.Reasoner(Probe.Option("a"));
            reasoner.Sources.Add(new ListSource("one", first, Probe.Option("x"), Probe.Option("a")));
            reasoner.Sources.Add(new ListSource("two", Probe.Option("x")));
            reasoner.Sources.Add(new ListSource("one", Probe.Option("x"), Probe.Option("y")));
            var memory = Probe.Memory();

            var decision = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0.21f));

            var ids = memory.Log[0].Candidates.Select(candidate => candidate.OptionId);
            Assert.That(ids, Is.EqualTo(new[] { "a", "one:x", "one:a", "two:x", "one:y" }),
                "Own options first, then each source in order; a repeated id is merged.");
            Assert.That(decision.Action, Is.SameAs(first.Action), "The first of a merged id wins.");
        }

        #endregion
    }
}
