using UnityEditor;

namespace UtilityAI.EditorTools
{
    /** <summary>Draws a shipped consideration with its curve preview.</summary> */
    [CustomPropertyDrawer(typeof(CurveConsideration<>), true)]
    [CustomPropertyDrawer(typeof(ConditionConsideration<>), true)]
    public sealed class ConsiderationDrawer : AuthoringDrawer
    {
        #region Helpers

        protected override void Paint(Painter painter, SerializedProperty property) => FieldView.Draw(painter, property);

        #endregion
    }
}
