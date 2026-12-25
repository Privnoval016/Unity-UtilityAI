using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>A reasoner asset's inspector: findings, the reasoner inline, then the game's own fields.</summary> */
    [CustomEditor(typeof(ReasonerAsset<,,>), true)]
    public sealed class ReasonerAssetEditor : Editor
    {
        #region Private Fields

        private readonly ViewState _state = new();

        #endregion

        #region Public API

        /** <inheritdoc /> */
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var reasoner = serializedObject.FindProperty("reasoner");
            Painter.Layout(_state, painter => Paint(painter, reasoner));

            DrawPropertiesExcluding(serializedObject, "m_Script", "reasoner");
            serializedObject.ApplyModifiedProperties();
        }

        #endregion

        #region Helpers

        private void Paint(Painter painter, SerializedProperty reasoner)
        {
            var asset = (ScriptableObject)target;
            if (SerializationUtility.HasManagedReferencesWithMissingTypes(asset))
                painter.Warning(ReasonerAssets.MissingTypes);
            ReasonerView.Draw(painter, reasoner, true);
        }

        #endregion
    }
}
