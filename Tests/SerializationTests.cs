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
            gated.CommitTime = 2.5f;
            gated.Considerations.Add(new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(3f), 2f, 6f,
                new PowerCurve(3f) { Inverted = true }));
            gated.Considerations.Add(new CurveConsideration<ProbeContext>(new ConstantReading<ProbeContext>(0.5f), 0f, 1f,
                new LogisticCurve(0.2f, 7f)));
            gated.Considerations.Add(new CurveConsideration<ProbeContext>(new TimesChosen<ProbeContext>(), 0f, 4f,
                new StepCurve(0f)));
            gated.Considerations.Add(new CurveConsideration<ProbeContext>(new DecisionsSinceChosen<ProbeContext>(),
                new CustomCurve(AnimationCurve.Linear(0f, 0f, 1f, 0.5f))));
            gated.Considerations.Add(new CurveConsideration<ProbeContext>(new SecondsSinceChosen<ProbeContext>()));
            gated.Considerations.Add(new ConditionConsideration<ProbeContext>(new Fact("on"), 0.9f, 0.1f));
            _original.Reasoner.Selection.Inertia = 1.5f;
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

            Assert.That(options[0].CommitTime, Is.EqualTo(2.5f), "The commit time is kept.");
            Assert.That(_copy.Reasoner.Selection.Inertia, Is.EqualTo(1.5f), "Inertia is kept.");
            Assert.That(options[0].Considerations, Has.Count.EqualTo(gated.Considerations.Count));
            var holding = new ProbeContext();
            holding.Facts.Add("on");
            for (var i = 0; i < gated.Considerations.Count; i++)
                Assert.That(options[0].Considerations[i].Evaluate(holding, OptionHistory.Never),
                    Is.EqualTo(gated.Considerations[i].Evaluate(holding, OptionHistory.Never)).Within(1e-5f),
                    $"Consideration {i} is kept with its reading, range and curve.");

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

        [Test]
        public void SubjectsByActionSurviveSerialization()
        {
            var original = ScriptableObject.CreateInstance<ProbeTargetsAsset>();
            var copy = ScriptableObject.CreateInstance<ProbeTargetsAsset>();
            try
            {
                original.Reasoner.Order = ChoiceOrder.Together;
                original.Reasoner.ActionSubjects = new RowSubjects("self", new ProbeSubject("d", 1f, 2f));
                original.Reasoner.Options.Add(Targets.Option("row"));

                EditorJsonUtility.FromJsonOverwrite(EditorJsonUtility.ToJson(original), copy);

                var memory = Probe.Memory();
                copy.Reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom());
                Assert.That(Probe.Judged(memory, "row").SubjectLabel, Is.EqualTo("d"), "The listed subjects are kept.");
                Assert.That(Probe.Judged(memory, "row").SubjectWorth, Is.EqualTo(2f), "Their worth is kept.");
            }
            finally
            {
                Object.DestroyImmediate(original);
                Object.DestroyImmediate(copy);
            }
        }

        [Test]
        public void SubjectPiecesSurviveSerialization()
        {
            var original = ScriptableObject.CreateInstance<ProbeTargetsAsset>();
            var copy = ScriptableObject.CreateInstance<ProbeTargetsAsset>();
            try
            {
                var option = Targets.Option("hit", 1f, new ProbeSubject("a", 1f), new ProbeSubject("b", 3f));
                option.SubjectStep = SubjectStep.Proportional;
                var overridden = Targets.Option("own", 1f, new ProbeSubject("c"));
                overridden.SubjectWeight = new FixedWorth(4f);
                original.Reasoner.Order = ChoiceOrder.Together;
                original.Reasoner.SubjectWeight = new OwnWorth();
                original.Reasoner.Options.Add(option);
                original.Reasoner.Options.Add(overridden);

                EditorJsonUtility.FromJsonOverwrite(EditorJsonUtility.ToJson(original), copy);

                Assert.That(copy.Reasoner.Order, Is.EqualTo(ChoiceOrder.Together), "The order is kept.");
                Assert.That(copy.Reasoner.Options[0].SubjectStep, Is.EqualTo(SubjectStep.Proportional));
                var memory = Probe.Memory();
                copy.Reasoner.Decide(new ProbeContext(), memory, new ScriptedRandom(0f, 0f));
                Assert.That(Targets.Odds(memory, "hit", "b"), Is.EqualTo(0.375f).Within(1e-5f),
                    "The subjects and the reasoner's worth are kept.");
                Assert.That(Probe.Judged(memory, "own").SubjectWorth, Is.EqualTo(4f), "The option's own worth is kept.");
            }
            finally
            {
                Object.DestroyImmediate(original);
                Object.DestroyImmediate(copy);
            }
        }

        #endregion
    }
}
