using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>The Editor's icons the views use.</summary> */
    internal static class Icons
    {
        #region Properties

        public static GUIContent Warning => new(EditorGUIUtility.IconContent("console.warnicon.sml").image);

        public static GUIContent Duplicate =>
            new(EditorGUIUtility.IconContent("TreeEditor.Duplicate").image, "Duplicate");

        #endregion
    }
}
