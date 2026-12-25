using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UtilityAI.Tests;

namespace UtilityAI.EditorTools.Tests
{
    /** <summary>The window draws a made log.</summary> */
    public sealed class WindowSmokeTests
    {
        #region Private Fields

        private MadeAgent _agent;
        private List<IDecisionLogSource> _others;
        private UtilityAIWindow _window;

        #endregion

        #region Public API

        [SetUp]
        public void SetUp()
        {
            _agent = new MadeAgent("zz smoke agent");
            Probe.Reasoner(Probe.Option("one"), Probe.Option("two"), Probe.Option("three", 0f))
                .Decide(new ProbeContext(), _agent.Memory, new ScriptedRandom(0f));
            _others = new List<IDecisionLogSource>(DecisionLogRegistry.Sources);
            foreach (var other in _others) DecisionLogRegistry.Unregister(other);
            DecisionLogRegistry.Register(_agent);
            _window = ScriptableObject.CreateInstance<UtilityAIWindow>();
        }

        [TearDown]
        public void TearDown()
        {
            _window.Close();
            DecisionLogRegistry.Unregister(_agent);
            foreach (var other in _others) DecisionLogRegistry.Register(other);
        }

        [Test]
        public void TheWindow_DrawsARowForEachCandidate()
        {
            Assert.That(DecisionLogRegistry.Sources, Has.Count.EqualTo(1), "Only the made agent is registered.");
            _window.ShowUtility();
            _window.position = new Rect(100f, 100f, 720f, 500f);
            _window.Refresh();

            Draw();
            Assert.That(_window.DrawnRows, Is.EqualTo(3), "The newest record starts open.");

            _window.SetAllOpen(false);
            Draw();
            Assert.That(_window.DrawnRows, Is.Zero, "Folded, no candidate is drawn.");
        }

        #endregion

        #region Helpers

        private void Draw()
        {
            _window.SendEvent(new Event { type = EventType.Layout });
            _window.SendEvent(new Event { type = EventType.Repaint });
        }

        #endregion
    }
}
