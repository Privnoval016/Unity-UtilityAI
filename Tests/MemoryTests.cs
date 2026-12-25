using NUnit.Framework;
using UnityEngine;

namespace UtilityAI.Tests
{
    /** <summary>Commits, limits, lasting actions and capture.</summary> */
    public sealed class MemoryTests
    {
        #region Public API

        [Test]
        public void CooldownInCommits_CountsAsDocumented()
        {
            var option = Probe.Option("a");
            option.Limits.CooldownCommits = 2;
            var memory = Probe.Memory();
            for (var i = 0; i < 4; i++) memory.CommitNothing();
            Probe.Use(memory, "a");

            Assert.That(Probe.DropOf(option, memory), Is.EqualTo(DropReason.Cooldown), "Barred for commit 6.");
            Assert.That(Probe.Judged(memory, "a").DropDetail, Is.EqualTo("Cooldown: 2 left"));
            memory.CommitNothing();
            Assert.That(Probe.DropOf(option, memory), Is.EqualTo(DropReason.Cooldown), "Barred for commit 7.");
            memory.CommitNothing();
            Assert.That(Probe.DropOf(option, memory), Is.EqualTo(DropReason.None), "Usable again for commit 8.");
        }

        [Test]
        public void CooldownInSeconds_UsesTheClock()
        {
            var option = Probe.Option("a");
            option.Limits.CooldownSeconds = 5f;
            var clock = new ManualClock { Now = 10d };
            var memory = Probe.Memory(clock);
            Probe.Use(memory, "a");

            clock.Now = 14.5d;
            Assert.That(Probe.DropOf(option, memory), Is.EqualTo(DropReason.CooldownSeconds), "4.5 of 5 seconds passed.");
            clock.Now = 3d;
            Assert.That(Probe.DropOf(option, memory), Is.EqualTo(DropReason.CooldownSeconds), "Going back passes no time.");
            clock.Now = 3.25d;
            Assert.That(Probe.DropOf(option, memory), Is.EqualTo(DropReason.CooldownSeconds), "4.75 seconds passed.");
            clock.Now = 3.75d;
            Assert.That(Probe.DropOf(option, memory), Is.EqualTo(DropReason.None), "Time runs on after going back.");
        }

        [Test]
        public void MostInARow_BreaksOnAnotherCommit()
        {
            var option = Probe.Option("a");
            option.Limits.MostInARow = 2;
            var memory = Probe.Memory();

            Probe.Use(memory, "a");
            Assert.That(Probe.DropOf(option, memory), Is.EqualTo(DropReason.None), "One in a row of two.");
            Probe.Use(memory, "a");
            Assert.That(Probe.DropOf(option, memory), Is.EqualTo(DropReason.MostInARow));
            Probe.Use(memory, "b");
            Assert.That(Probe.DropOf(option, memory), Is.EqualTo(DropReason.None), "Another commit breaks the streak.");
            Probe.Use(memory, "a");
            Assert.That(Probe.DropOf(option, memory), Is.EqualTo(DropReason.None), "The streak starts over.");
        }

        [Test]
        public void MostInARowOne_OnlyOption_FallsBackThenReturns()
        {
            var option = Probe.Option("a");
            option.Limits.MostInARow = 1;
            var reasoner = Probe.Reasoner(option, Probe.Fallback("rest"));
            var memory = Probe.Memory();
            var seen = new string[3];

            for (var i = 0; i < seen.Length; i++)
            {
                var decision = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom());
                seen[i] = decision.OptionId;
                memory.Commit(decision);
            }

            Assert.That(seen, Is.EqualTo(new[] { "a", "rest", "a" }), "The fallback breaks the streak.");
        }

        [Test]
        public void CommitNothing_BreaksStreaksAndRunsCooldowns()
        {
            var streak = Probe.Option("a");
            streak.Limits.MostInARow = 1;
            var cooling = Probe.Option("a");
            cooling.Limits.CooldownCommits = 1;
            var memory = Probe.Memory();
            Probe.Use(memory, "a");

            Assert.That(Probe.DropOf(streak, memory), Is.EqualTo(DropReason.MostInARow));
            Assert.That(Probe.DropOf(cooling, memory), Is.EqualTo(DropReason.Cooldown));
            memory.CommitNothing();
            Assert.That(Probe.DropOf(streak, memory), Is.EqualTo(DropReason.None), "Nothing breaks a streak.");
            Assert.That(Probe.DropOf(cooling, memory), Is.EqualTo(DropReason.None), "Nothing runs a cooldown.");
        }

        [Test]
        public void OnlyAfterAndNeverAfter_BeforeAnyCommit()
        {
            var only = Probe.Option("only");
            only.Limits.OnlyAfter.Add("x");
            var never = Probe.Option("never");
            never.Limits.NeverAfter.Add("x");
            var memory = Probe.Memory();

            Assert.That(Probe.DropOf(only, memory), Is.EqualTo(DropReason.OnlyAfter), "False before any commit.");
            Assert.That(Probe.DropOf(never, memory), Is.EqualTo(DropReason.None), "True before any commit.");
            Probe.Use(memory, "x");
            Assert.That(Probe.DropOf(only, memory), Is.EqualTo(DropReason.None));
            Assert.That(Probe.DropOf(never, memory), Is.EqualTo(DropReason.NeverAfter));
            memory.CommitNothing();
            Assert.That(Probe.DropOf(only, memory), Is.EqualTo(DropReason.OnlyAfter), "Nothing came last.");
        }

        [Test]
        public void ARunningOption_IsExemptAndContinues()
        {
            var option = Probe.Option("a");
            option.Limits.PerLifetime = 1;
            option.Limits.MostInARow = 1;
            option.Limits.CooldownCommits = 2;
            var reasoner = Probe.Reasoner(option);
            var memory = Probe.Memory();

            memory.Begin(reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom()));
            var again = reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom());
            Assert.That(again.OptionId, Is.EqualTo("a"), "The running option is exempt from its limits.");
            memory.Begin(again);
            Assert.That(memory.TimesChosen("a"), Is.EqualTo(1), "Continuing is no new use.");
            Assert.That(memory.Commits, Is.Zero, "Beginning commits nothing.");

            memory.End();
            Assert.That(memory.Commits, Is.EqualTo(1), "Ending commits once.");
            Assert.That(memory.Running.Count, Is.Zero);
            Assert.That(Probe.DropOf(option, memory), Is.EqualTo(DropReason.PerLifetime), "Limits apply once ended.");
        }

        [TestCase(CooldownAnchor.Begin, DropReason.None)]
        [TestCase(CooldownAnchor.End, DropReason.CooldownSeconds)]
        public void ALastingAction_CoolsFromItsAnchor(CooldownAnchor anchor, DropReason expected)
        {
            var option = Probe.Option("a");
            option.Limits.CooldownSeconds = 5f;
            option.Limits.CooldownFrom = anchor;
            var clock = new ManualClock();
            var memory = Probe.Memory(clock);
            memory.Begin(Probe.Reasoner(option).Decide(new ProbeContext(), memory, new ScriptedRandom()));

            clock.Now = 10d;
            memory.End();

            Assert.That(Probe.DropOf(option, memory), Is.EqualTo(expected), $"Cooldown counted from {anchor}.");
        }

        [Test]
        public void DecideChangesNothing()
        {
            var option = Probe.Option("a");
            option.Limits.MostInARow = 1;
            var reasoner = Probe.Reasoner(option, Probe.Fallback("rest"));
            var memory = Probe.Memory();

            for (var i = 0; i < 5; i++)
                Assert.That(reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom()).OptionId, Is.EqualTo("a"),
                    "Deciding alone changes nothing.");
            Assert.That(memory.Commits, Is.Zero);
            Assert.That(memory.TimesChosen("a"), Is.Zero);

            memory.Commit(reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom()));
            Assert.That(reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom()).OptionId, Is.EqualTo("rest"),
                "Control: a committed choice changes the next decision.");
        }

        [Test]
        public void CaptureAndRestore_KeepLimits()
        {
            var lifetime = Probe.Option("lifetime");
            lifetime.Limits.PerLifetime = 1;
            var commits = Probe.Option("commits");
            commits.Limits.CooldownCommits = 5;
            var seconds = Probe.Option("seconds");
            seconds.Limits.CooldownSeconds = 10f;
            var streak = Probe.Option("streak");
            streak.Limits.MostInARow = 1;
            var after = Probe.Option("after");
            after.Limits.NeverAfter.Add("streak");
            var clock = new ManualClock();
            var memory = Probe.Memory(clock);
            foreach (var id in new[] { "lifetime", "commits", "seconds", "streak" }) Probe.Use(memory, id);
            clock.Now = 4d;

            var json = JsonUtility.ToJson(memory.Capture());
            var laterClock = new ManualClock { Now = 1000d };
            var restored = Probe.Memory(laterClock);
            restored.Restore(JsonUtility.FromJson<MemorySnapshot>(json));

            Assert.That(restored.Commits, Is.EqualTo(memory.Commits));
            Assert.That(Probe.DropOf(lifetime, restored), Is.EqualTo(DropReason.PerLifetime));
            Assert.That(Probe.DropOf(commits, restored), Is.EqualTo(DropReason.Cooldown));
            Assert.That(Probe.DropOf(seconds, restored), Is.EqualTo(DropReason.CooldownSeconds));
            Assert.That(Probe.Judged(restored, "seconds").DropAmount, Is.EqualTo(6f).Within(1e-3f),
                "The time left is kept on another clock.");
            Assert.That(Probe.DropOf(streak, restored), Is.EqualTo(DropReason.MostInARow));
            Assert.That(Probe.DropOf(after, restored), Is.EqualTo(DropReason.NeverAfter));

            laterClock.Now = 1006d;
            Assert.That(Probe.DropOf(seconds, restored), Is.EqualTo(DropReason.None));
        }

        [Test]
        public void ExternalChoices_AppearInTheLog()
        {
            var memory = Probe.Memory();
            Probe.Use(memory, "a");

            memory.Log.RecordExternal("Charged blow", "charged");

            Assert.That(memory.Log.Count, Is.EqualTo(2), "The external choice sits beside the decision.");
            Assert.That(memory.Log[0].Kind, Is.EqualTo(DecisionKind.External));
            Assert.That(memory.Log[0].ChosenLabel, Is.EqualTo("Charged blow"));
            Assert.That(memory.Log[0].Reason, Is.EqualTo("charged"));

            memory.Log.Recording = false;
            memory.Log.RecordExternal("Ignored", "off");
            Assert.That(memory.Log.Count, Is.EqualTo(2), "Nothing is logged while not recording.");
        }

        #endregion
    }
}
