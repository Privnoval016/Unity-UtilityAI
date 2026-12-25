using System.Linq;
using NUnit.Framework;
using UtilityAI.Tests;

namespace UtilityAI.EditorTools.Tests
{
    /** <summary>What the drawers and the window show: headlines, fields by mode, headings and trimming.</summary> */
    public sealed class FormTests
    {
        private interface INothing { }

        #region Public API

        [Test]
        public void ASummaryThatRepeatsTheLabel_IsLeftOut()
        {
            var same = new Option<ProbeContext, SummedDeed, NoSubject>("a", new SummedDeed("Eat")) { Label = "eat" };
            var other = new Option<ProbeContext, SummedDeed, NoSubject>("b", new SummedDeed("Bread")) { Label = "Eat" };

            Assert.That(OptionText.Headline(same), Does.Not.Contain(":"));
            Assert.That(OptionText.Headline(other), Does.StartWith("Eat: Bread"));
        }

        [Test]
        public void Flags_FollowTheLabel()
        {
            var fallback = OptionText.Headline(Probe.Fallback("rest"));
            var nested = OptionText.Headline(Probe.Parent("home", Probe.Reasoner()));

            Assert.That(fallback, Does.StartWith("rest (Fallback)"));
            Assert.That(nested, Does.StartWith("home (Nested)"));
        }

        [Test]
        public void FindingsName_TheirOptionAndItsPlace()
        {
            var idle = Probe.Option("idle");
            idle.Action = null;
            var twin = Probe.Option("twin");
            twin.Id = "idle";
            var messages = ReasonerValidation.Validate(Probe.Reasoner(Probe.Option("a"), idle, twin));

            var nothing = messages.Single(message => message.Text.Contains("does nothing"));
            var duplicate = messages.Single(message => message.NeedsId);

            Assert.That(nothing.ToString(), Does.StartWith("'idle' does nothing"));
            Assert.That(nothing.Option, Is.EqualTo(1));
            Assert.That(duplicate.Option, Is.EqualTo(2));
            Assert.That(ProblemText.Summary(1), Is.EqualTo("1 problem"));
            Assert.That(ProblemText.Summary(messages.Count), Does.EndWith("problems"));
        }

        [Test]
        public void AChildsFindings_AreMarkedAsTheChilds()
        {
            var idle = Probe.Option("idle");
            idle.Action = null;
            var messages = ReasonerValidation.Validate(Probe.Reasoner(Probe.Parent("home", Probe.Reasoner(idle))));

            var nested = messages.Single(message => message.Text.Contains("does nothing"));

            Assert.That(nested.Nested, Is.True);
            Assert.That(nested.Option, Is.Zero, "It sits under the outer option.");
        }

        [Test]
        public void Advanced_OpensWhenSomethingInItIsSet()
        {
            Assert.That(FieldModes.OpensAdvanced(0f, false, false, false, false), Is.False, "Control: all at rest.");
            Assert.That(FieldModes.OpensAdvanced(1f, false, false, false, false), Is.True);
            Assert.That(FieldModes.OpensAdvanced(0f, true, false, false, false), Is.True);
            Assert.That(FieldModes.OpensAdvanced(0f, false, true, false, false), Is.True);
            Assert.That(FieldModes.OpensAdvanced(0f, false, false, true, false), Is.True);
            Assert.That(FieldModes.OpensAdvanced(0f, false, false, false, true), Is.True);
        }

        [Test]
        public void FieldsThatDoNothing_AreHidden()
        {
            Assert.That(FieldModes.ShowsBestShare(WithinTier.All), Is.False);
            Assert.That(FieldModes.ShowsBestShare(WithinTier.BestShare), Is.True);
            Assert.That(FieldModes.ShowsTopN(WithinTier.All), Is.False);
            Assert.That(FieldModes.ShowsTopN(WithinTier.TopN), Is.True);
            Assert.That(FieldModes.ShowsCooldownFrom(0, 0f), Is.False);
            Assert.That(FieldModes.ShowsCooldownFrom(1, 0f), Is.True);
            Assert.That(FieldModes.ShowsSubjectWeight(ChoiceOrder.OptionFirst, false), Is.False);
            Assert.That(FieldModes.ShowsSubjectWeight(ChoiceOrder.OptionFirst, true), Is.True);
            Assert.That(FieldModes.ShowsSubjectWeight(ChoiceOrder.Together, false), Is.True);
            Assert.That(FieldModes.ShowsSubjectStep(ChoiceOrder.SubjectFirst, true), Is.False);
            Assert.That(FieldModes.ShowsSubjectStep(ChoiceOrder.OptionFirst, true), Is.True);
        }

        [Test]
        public void AHostsForm_HidesAndRenames()
        {
            var form = new ReasonerForm().Hide(ReasonerFields.Order).Rename(ReasonerFields.CooldownCommits, "Wait");

            Assert.That(form.Shows(ReasonerFields.Order), Is.False);
            Assert.That(form.Shows(ReasonerFields.CooldownSeconds), Is.True, "Control: timed by default.");
            Assert.That(form.NameOf(ReasonerFields.CooldownCommits), Is.EqualTo("Wait"));
            Assert.That(form.NameOf(ReasonerFields.Weight), Is.Null, "The field's own name.");

            form.Untimed = true;
            Assert.That(form.Shows(ReasonerFields.CooldownSeconds), Is.False);
            Assert.That(form.Shows(ReasonerFields.CommitTime), Is.False);
        }

        [Test]
        public void APickerWithNoTypes_IsKnown()
        {
            Assert.That(Pickable.Reference(typeof(INothing)), Is.False);
            Assert.That(Pickable.Reference(typeof(IResponseCurve)), Is.True);
            Assert.That(Pickable.Asset(typeof(ReasonerAsset<ProbeContext, ProbeAction, NoSubject>)), Is.True);
            Assert.That(Pickable.Asset(typeof(ReasonerAsset<FormTests, ProbeAction, NoSubject>)), Is.False);
        }

        [Test]
        public void ALimitsId_IsShownByName_OrAsMissing()
        {
            var option = Probe.Option("a");
            option.Label = "Up/Down";
            var choices = IdChoices.For(Probe.Reasoner(option));

            Assert.That(IdChoices.Shown(choices, "a"), Is.EqualTo("Up∕Down"), "A slash would make a submenu.");
            Assert.That(IdChoices.Shown(choices, "gone"), Is.EqualTo("Missing: gone"));
            Assert.That(IdChoices.Shown(choices, string.Empty), Is.EqualTo("Pick an option"));
        }

        [Test]
        public void Text_IsTrimmedToItsWidth()
        {
            Assert.That(TextFit.Trim("abcdef", 10f, text => text.Length), Is.EqualTo("abcdef"));
            Assert.That(TextFit.Trim("abcdef", 4f, text => text.Length), Is.EqualTo("abc…"));
            Assert.That(TextFit.Trim("abcdef", 0f, text => text.Length), Is.EqualTo("…"));
        }

        [Test]
        public void Values_ShareAColumn_UntilTheRowIsNarrow()
        {
            var column = LabelColumn.At(0f, 400f);

            Assert.That(10f + LabelColumn.LabelWidth(column, 10f, 390f), Is.EqualTo(column));
            Assert.That(40f + LabelColumn.LabelWidth(column, 40f, 360f), Is.EqualTo(column));
            Assert.That(200f - LabelColumn.LabelWidth(column, 0f, 200f), Is.GreaterThanOrEqualTo(100f),
                "The value keeps its room.");
        }

        [Test]
        public void Headings_SayWhatAnEntryIs()
        {
            var consideration = new ConditionConsideration<ProbeContext>(new Fact("on"), 1f, 0f);
            var unnamed = EntryTitles.Consideration(new AuthoredPart(consideration));
            consideration.Label = "Hungry";

            Assert.That(unnamed, Is.EqualTo("Condition Consideration"));
            Assert.That(EntryTitles.Consideration(new AuthoredPart(consideration)), Is.EqualTo("Hungry"));
            Assert.That(EntryTitles.Boost(new AuthoredPart(new Fact("on")), 2), Is.EqualTo("Fact: tier +2"));
            Assert.That(EntryTitles.Boost(default, 1), Does.StartWith("No condition"));
            Assert.That(EntryTitles.Part(default), Is.EqualTo("Empty"));
            Assert.That(PathIndex.Of("reasoner.options.Array.data[12]"), Is.EqualTo(12));
            Assert.That(PathIndex.Of("reasoner"), Is.EqualTo(-1));
        }

        [Test]
        public void AFold_IsItsDefaultUntilTheUserChooses()
        {
            var memory = Probe.Memory();
            memory.Log.RecordExternal("a", null);
            var record = memory.Log[0];
            var folds = new RecordFolds();

            Assert.That(folds.IsOpen(record, -1, true), Is.True);
            Assert.That(folds.IsOpen(record, -1, false), Is.False);
            folds.Set(record, -1, false);
            Assert.That(folds.IsOpen(record, -1, true), Is.False);
        }

        [Test]
        public void AMarker_OnAnEdge_IsNotShown()
        {
            Assert.That(CurveSamples.ShowsMarker(0f), Is.False);
            Assert.That(CurveSamples.ShowsMarker(1f), Is.False);
            Assert.That(CurveSamples.ShowsMarker(0.5f), Is.True);
        }

        #endregion
    }
}
