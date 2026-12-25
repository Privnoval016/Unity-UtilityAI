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
            var width = _state.Width > 0f ? _state.Width : EditorGUIUtility.currentViewWidth - 30f;

            var measure = new Painter(new Rect(0f, 0f, width, 0f), false, _state);
            Paint(measure, reasoner);
            var area = GUILayoutUtility.GetRect(0f, measure.Height, GUILayout.ExpandWidth(true));
            if (Event.current.type == EventType.Repaint) _state.Width = area.width;

            var labels = EditorGUIUtility.labelWidth;
            Paint(new Painter(area, true, _state), reasoner);
            EditorGUIUtility.labelWidth = labels;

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
