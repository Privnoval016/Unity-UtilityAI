using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UtilityAI.Tests;

namespace UtilityAI.EditorTools.Tests
{
    /** <summary>Each drawer draws, and grows when unfolded.</summary> */
    public sealed class DrawerSmokeTests
    {
        private const string Option = "reasoner.options.Array.data[0]";

        #region Private Fields

        private ProbeReasonerAsset _asset;
        private SerializedObject _serialized;

        #endregion

        #region Public API

        [SetUp]
        public void SetUp()
        {
            _asset = ScriptableObject.CreateInstance<ProbeReasonerAsset>();
            var option = Probe.Option("first");
            option.Considerations.Add(new CurveConsideration<ProbeContext>(new TimesChosen<ProbeContext>()));
            _asset.Reasoner.Options.Add(option);
            _serialized = new SerializedObject(_asset);
        }

        [TearDown]
        public void TearDown()
        {
            _serialized.Dispose();
            Object.DestroyImmediate(_asset);
        }

        [Test]
        public void TheOptionDrawer_DrawsAndGrows() => AssertGrows(new OptionDrawer(), Option);

        [Test]
        public void TheReasonerDrawer_DrawsAndGrows()
        {
            var drawer = new ReasonerDrawer();
            Draw(drawer, _serialized.FindProperty("reasoner"), false);

            AssertGrows(drawer, "reasoner");
        }

        [Test]
        public void AnAssetsOwnReasoner_StartsUnfolded()
        {
            var property = _serialized.FindProperty("reasoner");
            var drawer = new ReasonerDrawer();

            var first = Draw(drawer, property, false);
            var folded = Draw(drawer, property, false);

            Assert.That(first, Is.GreaterThan(folded), "Unfolded on first sight, then as the user leaves it.");
        }

        [Test]
        public void TheConsiderationDrawer_DrawsAndGrows() =>
            AssertGrows(new ConsiderationDrawer(), Option + ".considerations.Array.data[0]");

        [Test]
        public void TheAssetEditor_Draws()
        {
            var editor = Editor.CreateEditor(_asset, typeof(ReasonerAssetEditor));
            try
            {
                var ran = false;
                Assert.That(editor, Is.InstanceOf<ReasonerAssetEditor>(), "The package's editor is made for a closed asset type.");
                SmokeWindow.Run(() =>
                {
                    editor.OnInspectorGUI();
                    ran = true;
                });
                Assert.That(ran, Is.True, "The editor's draw ran to its end.");
            }
            finally
            {
                Object.DestroyImmediate(editor);
            }
        }

        #endregion

        #region Helpers

        private void AssertGrows(AuthoringDrawer drawer, string path)
        {
            var property = _serialized.FindProperty(path);
            var folded = Draw(drawer, property, false);
            var unfolded = Draw(drawer, property, true);

            Assert.That(folded, Is.GreaterThan(0f), "The folded draw ran.");
            Assert.That(unfolded, Is.GreaterThan(folded), "Unfolded is taller.");
        }

        private static float Draw(AuthoringDrawer drawer, SerializedProperty property, bool expanded)
        {
            property.isExpanded = expanded;
            var height = 0f;
            var drawn = 0f;
            SmokeWindow.Run(() =>
            {
                var label = new GUIContent(property.displayName);
                height = drawer.GetPropertyHeight(property, label);
                drawer.OnGUI(new Rect(0f, 0f, 400f, height), property, label);
                drawn = drawer.DrawnHeight;
            });
            Assert.That(drawn, Is.EqualTo(height).Within(0.5f), "The measured height is the drawn height.");
            return drawn;
        }

        #endregion
    }
}
