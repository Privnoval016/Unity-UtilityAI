using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UtilityAI.Tests;

namespace UtilityAI.EditorTools.Tests
{
    /** <summary>The window's headlines, rows, text, names and notices.</summary> */
    public sealed class WindowTextTests
    {
        #region Public API

        [Test]
        public void AHeadline_SaysTheOddsTheRivalsAndTheTier()
        {
            var agent = new MadeAgent("a");
            Probe.Reasoner(Probe.Option("low"), Probe.Option("one", 3f, 1), Probe.Option("two", 1f, 1))
                .Decide(new ProbeContext(), agent.Memory, new ScriptedRandom(0f));

            var headline = RecordHeadline.Of(agent.Log[0]);

            Assert.That(headline, Is.EqualTo("Chose one, 75% of 2 in tier 1"));
        }

        [Test]
        public void ANestedChoice_CountsOnlyItsSiblings()
        {
            var agent = new MadeAgent("a");
            var child = Probe.Reasoner(Probe.Option("c"), Probe.Option("d"),
                Probe.Parent("e", Probe.Reasoner(Probe.Option("f"), Probe.Option("g"))));
            Probe.Reasoner(Probe.Parent("p", child)).Decide(new ProbeContext(), agent.Memory, new ScriptedRandom(0f));

            Assert.That(RecordHeadline.Of(agent.Log[0]), Does.StartWith("Chose c,").And.Contain("of 3 in tier 0"),
                "Its siblings count, never the options nested under one of them.");
        }

        [Test]
        public void TheOtherKinds_AreSaidInWords()
        {
            var agent = new MadeAgent("a");

            Probe.Reasoner().Decide(new ProbeContext(), agent.Memory, new ScriptedRandom());
            Assert.That(RecordHeadline.Of(agent.Log[0]), Does.StartWith("Chose nothing"));

            Probe.Reasoner(Probe.Fallback("rest")).Decide(new ProbeContext(), agent.Memory, new ScriptedRandom());
            Assert.That(RecordHeadline.Of(agent.Log[0]), Does.Contain("fell back to rest"));

            agent.Log.RecordExternal("wait", "no time");
            Assert.That(RecordHeadline.Of(agent.Log[0]), Is.EqualTo("Outside the reasoner: wait (no time)"));
        }

        [Test]
        public void TheNewestDecision_IsOpened_PassingOutsideChoices()
        {
            var agent = new MadeAgent("a");
            Probe.Reasoner(Probe.Option("strike")).Decide(new ProbeContext(), agent.Memory, new ScriptedRandom());
            agent.Log.RecordExternal("charged", "held");
            var records = new List<DecisionRecord> { agent.Log[0], agent.Log[1] };

            Assert.That(RecordText.NewestDecision(records), Is.EqualTo(1), "An outside choice is passed for the decision under it.");
            Assert.That(RecordText.NewestDecision(new List<DecisionRecord> { agent.Log[0] }), Is.EqualTo(-1), "Only outside choices: none opens.");
            Assert.That(RecordText.NewestDecision(new List<DecisionRecord>()), Is.EqualTo(-1));
        }

        [Test]
        public void Rows_SortByTierThenOdds_WithNestedUnderTheirParent()
        {
            var agent = new MadeAgent("a");
            var gated = Probe.Option("gated", 1f, 1);
            gated.Gate = new Fact("never");
            var child = Probe.Reasoner(Probe.Option("small"), Probe.Option("big", 4f));
            var parent = Probe.Parent("parent", child);
            parent.Tier = 1;
            parent.Weight = 3f;
            Probe.Reasoner(Probe.Option("low"), gated, parent, Probe.Option("high", 1f, 1))
                .Decide(new ProbeContext(), agent.Memory, new ScriptedRandom(0f, 0f));

            var rows = CandidateRows.Of(agent.Log[0]);

            Assert.That(rows.Select(row => row.Name),
                Is.EqualTo(new[] { "parent", "big", "small", "high", "gated", "low" }));
            Assert.That(rows.Single(row => row.Name == "gated").Reason, Is.EqualTo("When false: Fact"), "A gate without a summary is named by its type.");
            Assert.That(rows.Single(row => row.Name == "low").Reason, Is.EqualTo("Lower tier"));
            Assert.That(rows.Single(row => row.Name == "high").Reason, Is.Empty, "Control: in the roll, no reason.");
            Assert.That(rows.Single(row => row.Chosen).Name, Is.EqualTo("small").Or.EqualTo("big"));
        }

        [Test]
        public void AFailedGate_IsNamedByItsSummary_AlsoFromACopy()
        {
            var agent = new MadeAgent("a");
            var option = Probe.Option("one");
            option.Gate = new SummedCondition();
            Probe.Reasoner(option, Probe.Option("two")).Decide(new ProbeContext(), agent.Memory, new ScriptedRandom());

            var rows = CandidateRows.Of(agent.Log[0].Copy());

            Assert.That(rows.Single(row => row.Name == "one").Reason, Is.EqualTo("When false: Health below a third"));
        }

        [Test]
        public void ASourcesLine_IsReadAndCopied_AndAbsentWithoutOne()
        {
            var agents = new[] { new MadeAgent("a") { Description = "Seed 1234" }, new MadeAgent("b") };

            var taken = AgentCapture.Take(agents, null);

            Assert.That(taken[0].Description, Is.EqualTo("Seed 1234"));
            Assert.That(taken[1].Description, Is.Null, "Control: a plain source has none.");
            Assert.That(RecordText.Of("a", taken[0].Records, taken[0].Description), Does.Contain("Seed 1234"));
        }

        [Test]
        public void CopiedText_HoldsTheHeadlineAndEveryCandidate()
        {
            var agent = new MadeAgent("a");
            var option = Probe.Option("one");
            option.Considerations.Add(new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(1f)));
            Probe.Reasoner(option, Probe.Option("two")).Decide(new ProbeContext(), agent.Memory, new ScriptedRandom(0f));

            var text = RecordText.Of("agent", new[] { agent.Log[0] });

            Assert.That(text, Does.Contain("agent").And.Contain("Chose one").And.Contain("two").And.Contain("Factor ")
                .And.Contain("Roll "));
        }

        [Test]
        public void RepeatedNames_AreNumbered_AndGoneObjectsMarked()
        {
            var target = ScriptableObject.CreateInstance<ProbeReasonerAsset>();
            var agents = new[] { new MadeAgent("guard"), new MadeAgent("guard") { Target = target }, new MadeAgent("cook") };
            var taken = AgentCapture.Take(agents, null);

            Object.DestroyImmediate(target);
            var names = AgentNames.Of(taken);

            Assert.That(names, Is.EqualTo(new[] { "guard #1", "guard #2 (destroyed)", "cook" }));
            Assert.That(AgentNames.Matches(names[0], "UAR"), Is.True);
            Assert.That(AgentNames.Matches(names[2], "uar"), Is.False);
        }

        [Test]
        public void ASnapshot_SurvivesTheRingWrapping()
        {
            var agent = new MadeAgent("a");
            agent.Log.RecordExternal("first", null);
            var taken = AgentCapture.Take(new[] { agent }, null);

            for (var i = 0; i < DecisionLog.Capacity; i++) agent.Log.RecordExternal("later", null);

            Assert.That(taken[0].Records[0].ChosenLabel, Is.EqualTo("first"));
            var again = AgentCapture.Take(new[] { agent }, taken);
            Assert.That(again[0].Records, Has.Count.EqualTo(DecisionLog.Capacity));
            Assert.That(again[0].Records[0].ChosenLabel, Is.EqualTo("later"));
        }

        [Test]
        public void Notices_ExplainAnEmptyWindow()
        {
            Assert.That(WindowMessage.For(0, false, false), Does.Contain("Enter Play Mode"));
            Assert.That(WindowMessage.For(0, true, false), Does.Contain("Register"));
            Assert.That(WindowMessage.For(1, false, true), Does.Contain("Play has ended"));
            Assert.That(WindowMessage.For(1, true, false), Is.Empty);
        }

        #endregion
    }
}
