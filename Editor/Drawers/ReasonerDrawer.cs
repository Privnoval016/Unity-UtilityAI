using UnityEditor;

namespace UtilityAI.EditorTools
{
    /** <summary>Draws any reasoner inline, folded under its label; an asset's own reasoner also warns of missing types, so an asset drawn by another inspector (Odin's) loses nothing.</summary> */
    [CustomPropertyDrawer(typeof(Reasoner<,,>), true)]
    public sealed class ReasonerDrawer : AuthoringDrawer
    {
        #region Helpers

        internal override void Paint(Painter painter, SerializedProperty property)
        {
            if (property.depth == 0
                && new AuthoredPart(property.serializedObject.targetObject).Capability<IAuthoredReasonerAsset>() != null)
                painter.State.StartOpen(property);

            var row = painter.Line();
            if (painter.Drawing)
                property.isExpanded = EditorGUI.Foldout(row, property.isExpanded, FieldView.Label(property), true);
            if (!property.isExpanded) return;
            painter.Indent();
            if (property.depth == 0 && SerializationUtility.HasManagedReferencesWithMissingTypes(property.serializedObject.targetObject))
                painter.Warning(ReasonerAssets.MissingTypes);
            ReasonerView.Draw(painter, property, true);
            painter.Outdent();
        }

        #endregion
    }
}
