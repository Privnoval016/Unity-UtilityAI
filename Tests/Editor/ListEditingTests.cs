using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UtilityAI.Tests;

namespace UtilityAI.EditorTools.Tests
{
    /** <summary>Adding, copying and undoing options through serialization.</summary> */
    public sealed class ListEditingTests
    {
        #region Private Fields

        private ProbeReasonerAsset _asset;
        private SerializedObject _serialized;

        #endregion

        #region Public API

        [SetUp]
        public void SetUp()
        {
            _asset = ScriptableObject.CreateInstance<ProbeReasonerAsset>();
            var option = Probe.Option("first", 3f, 2);
            option.Gate = new Fact("on");
            option.Considerations.Add(new CurveConsideration<ProbeContext>(new TimesChosen<ProbeContext>()));
            _asset.Reasoner.Options.Add(option);
            _serialized = new SerializedObject(_asset);
        }

        [TearDown]
        public void TearDown()
        {
            _serialized.Dispose();
            Undo.ClearUndo(_asset);
            Object.DestroyImmediate(_asset);
        }

        [Test]
        public void ACopy_HasItsOwnIdAndInstances()
        {
            ListEditing.Duplicate(Options(), 0, ListEditing.NewId);

            var options = _asset.Reasoner.Options;
            Assert.That(options, Has.Count.EqualTo(2));
            Assert.That(options[1].Id, Is.Not.Empty.And.Not.EqualTo("first"));
            Assert.That(options[1].Tier, Is.EqualTo(2), "The values are copied.");
            Assert.That(options[1].Gate, Is.Not.Null.And.Not.SameAs(options[0].Gate));
            Assert.That(options[1].Action, Is.Not.Null.And.Not.SameAs(options[0].Action));
            Assert.That(options[1].Considerations[0], Is.Not.Null.And.Not.SameAs(options[0].Considerations[0]));
        }

        [Test]
        public void AnAddedOption_IsEmptyWithItsOwnId()
        {
            ListEditing.Add(Options(), ListEditing.ResetOption);

            var added = _asset.Reasoner.Options[1];
            Assert.That(added.Id, Is.Not.Empty.And.Not.EqualTo("first"));
            Assert.That(added.Weight, Is.EqualTo(1f));
            Assert.That(added.Gate, Is.Null);
            Assert.That(added.Action, Is.Null);
            Assert.That(added.Considerations, Is.Empty);
            Assert.That(added.TierBoosts, Is.Empty);
            Assert.That(added.Tier, Is.Zero);
            Assert.That(added.IsFallback, Is.False);
            Assert.That(added.Child, Is.Null);
        }

        [Test]
        public void TheDrawersModel_SeesSharedInstances()
        {
            var options = _asset.Reasoner.Options;
            var shared = Probe.Option("second");
            shared.Gate = options[0].Gate;
            options.Add(shared);
            _serialized.Update();

            var model = AuthoredModel.Of<IAuthoredReasoner>(_serialized.FindProperty("reasoner"));

            Assert.That(model, Is.Not.Null);
            Assert.That(ReasonerValidation.Validate(model),
                Has.Some.Matches<ValidationMessage>(message => message.Text.Contains("same instance")));
        }

        [Test]
        public void Undo_TakesACopyBack()
        {
            Undo.IncrementCurrentGroup();
            ListEditing.Duplicate(Options(), 0, ListEditing.NewId);

            Undo.PerformUndo();

            Assert.That(_asset.Reasoner.Options, Has.Count.EqualTo(1));
            Assert.That(_asset.Reasoner.Options[0].Id, Is.EqualTo("first"));
        }

        #endregion

        #region Helpers

        private SerializedProperty Options() => _serialized.FindProperty("reasoner.options");

        #endregion
    }
}
