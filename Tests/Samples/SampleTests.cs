using System;
using System.Collections.Generic;
using NUnit.Framework;
using UtilityAI.Samples;

namespace UtilityAI.Tests
{
    /** <summary>The samples behave as they say.</summary> */
    public sealed class SampleTests
    {
        private const int Tries = 100;

        #region Public API

        [Test]
        public void AStarvingVillager_EatsOverAnythingElse()
        {
            var villager = new Villager(new SeededRandom(1), Probe.Memory());
            villager.Context.NearFridge = true;
            villager.Context.NearBed = true;
            villager.Context.Tiredness = 1f;
            villager.Context.Hunger = 1f;

            Assert.That(Chosen(villager.Act), Is.EquivalentTo(new[] { "Eat" }));
            villager.Context.NearFridge = false;
            Assert.That(Chosen(villager.Act), Has.No.Member("Eat"), "No fridge, no meal offered.");
        }

        [Test]
        public void AVillager_WorksByDayOnly()
        {
            var villager = new Villager(new SeededRandom(1), Probe.Memory());

            villager.Context.Hour = 12f;
            Assert.That(Chosen(villager.Act), Is.EquivalentTo(new[] { "Work" }));
            villager.Context.Hour = 23f;
            Assert.That(Chosen(villager.Act), Is.EquivalentTo(new[] { "Wander" }));
        }

        [Test]
        public void ASkirmisher_HoldsItsAttack_BlocksAboveIt_AndWaitsOutTheCooldown()
        {
            var clock = new ManualClock();
            var skirmisher = new Skirmisher(new SeededRandom(1), clock);
            skirmisher.Context.Distance = 1f;

            Assert.That(skirmisher.Think(), Is.EqualTo("Attack"));
            Assert.That(skirmisher.Think(), Is.EqualTo("Attack"), "Held while it runs.");

            skirmisher.Context.Threatened = true;
            Assert.That(skirmisher.Think(), Is.EqualTo("Block"), "A higher tier breaks the hold.");
            skirmisher.Context.Threatened = false;
            skirmisher.Finish();
            Assert.That(skirmisher.Think(), Is.Not.EqualTo("Attack"), "Cooling down.");

            skirmisher.Finish();
            clock.Now += 60d;
            Assert.That(skirmisher.Think(), Is.EqualTo("Attack"), "Ready again.");
        }

        [Test]
        public void ADuelist_OpensOnce_ThenFinishesOnlyTheWeak()
        {
            var duelist = new Duelist(7);
            var strong = new Rival("strong");
            var weak = new Rival("weak") { Health = 0.1f };
            duelist.Context.Rivals.Add(strong);
            duelist.Context.Rivals.Add(weak);

            Assert.That(duelist.Act().Item1, Is.EqualTo("Salute"));
            var finished = 0;
            for (var i = 0; i < Tries; i++)
            {
                var (action, rival) = duelist.Act();
                Assert.That(action, Is.EqualTo("Strike").Or.EqualTo("Finish"));
                Assert.That(rival, Is.Not.Null);
                if (action != "Finish") continue;
                finished++;
                Assert.That(rival, Is.SameAs(weak));
            }

            Assert.That(finished, Is.GreaterThan(0), "Control: the finish does happen.");
            Assert.That(duelist.Description, Does.Contain("7"));
        }

        [Test]
        public void ACompanion_PicksAGoalThenHow()
        {
            var companion = new Companion(new SeededRandom(1));

            Assert.That(companion.Act(), Is.EqualTo(new[] { "follow" }), "Nothing to protect or gather.");
            companion.Context.HerbsNearby = true;
            Assert.That(companion.Act(), Is.EqualTo(new[] { "gather", "gather/pick" }));
            companion.Context.OwnerInDanger = true;
            Assert.That(companion.Act(), Is.EqualTo(new[] { "protect", "protect/guard" }));
            companion.Context.OwnerHurt = true;
            Assert.That(companion.Act(), Is.EqualTo(new[] { "protect", "protect/heal" }));
        }

        #endregion

        #region Helpers

        private static HashSet<string> Chosen(Func<string> act)
        {
            var chosen = new HashSet<string>();
            for (var i = 0; i < Tries; i++) chosen.Add(act());
            return chosen;
        }

        #endregion
    }
}
