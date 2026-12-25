using UnityEditor;

namespace UtilityAI.EditorTools
{
    /** <summary>Draws any option.</summary> */
    [CustomPropertyDrawer(typeof(Option<,,>), true)]
    public sealed class OptionDrawer : AuthoringDrawer
    {
        #region Helpers

        protected override void Paint(Painter painter, SerializedProperty property) => OptionView.Draw(painter, property);

        #endregion
    }
}
