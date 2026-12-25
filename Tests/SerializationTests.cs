using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace UtilityAI.Tests
{
    /** <summary>A reasoner asset keeps its generic, polymorphic fields through Unity's serialization.</summary> */
    public sealed class SerializationTests
    {
        private ProbeReasonerAsset _original;
        private ProbeReasonerAsset _copy;

        #region Public API

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_original);
            Object.DestroyImmediate(_copy);
        }

        [Test]
        public void AReasonerAssetSurvivesSerialization()
        {
            _original = ScriptableObject.CreateInstance<ProbeReasonerAsset>();
            var gated = Probe.Option("gated", 2f, 1);
            gated.Gate = new Fact("on");
            gated.TierBoosts.Add(new TierBoost<ProbeContext>(new Fact("boost"), 3));
            gated.Limits.CooldownCommits = 4;
            _original.Reasoner.Options.Add(gated);
            _original.Reasoner.Options.Add(Probe.Parent("parent", Probe.Reasoner(Probe.Option("inner"))));

            _copy = ScriptableObject.CreateInstance<ProbeReasonerAsset>();
            EditorJsonUtility.FromJsonOverwrite(EditorJsonUtility.ToJson(_original), _copy);

            var options = _copy.Reasoner.Options;
            Assert.That(options, Has.Count.EqualTo(2), "Both options are kept.");
            Assert.That(options[0].Id, Is.EqualTo("gated"));
            Assert.That(options[0].Limits.CooldownCommits, Is.EqualTo(4), "The limits are kept.");
            Assert.That(options[0].TierBoosts, Has.Count.EqualTo(1), "The tier boost is kept.");
            Assert.That(options[0].Action, Is.Not.SameAs(gated.Action), "The copy holds its own action.");

            var context = new ProbeContext();
            var memory = Probe.Memory();
            Assert.That(_copy.Reasoner.Decide(context, memory, new ScriptedRandom()).Action.Name, Is.EqualTo("inner"),
                "The gate is kept: shut, the nested child is chosen through the parent.");
            context.Facts.Add("on");
            Assert.That(_copy.Reasoner.Decide(context, memory, new ScriptedRandom()).Action.Name, Is.EqualTo("gated"),
                "The gate is kept: open, the higher tier wins.");
            Assert.That(Probe.Judged(memory, "gated").Tier, Is.EqualTo(1), "Control: the boost's condition is kept and false.");
            context.Facts.Add("boost");
            _copy.Reasoner.Decide(context, memory, new ScriptedRandom());
            Assert.That(Probe.Judged(memory, "gated").Tier, Is.EqualTo(4), "The boost's condition and amount are kept.");
        }

        #endregion
    }
}
