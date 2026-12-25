using Extensions.Menus;
using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>The package's menu entries.</summary> */
    public static class UtilityAIMenus
    {
        internal const string Root = ToolMenus.Tools + "Utility AI/";

        #region Public API

        /** <summary>Logs one line for each finding in each reasoner asset.</summary> */
        [MenuItem(Root + "Validate Reasoner Assets", priority = ToolMenus.Commands)]
        public static void ValidateAssets()
        {
            var assets = 0;
            var findings = 0;
            foreach (var asset in ReasonerAssets.All())
            {
                assets++;
                foreach (var message in ReasonerAssets.Validate(asset))
                {
                    findings++;
                    Debug.LogWarning($"UtilityAI: {asset.name}: {message}", asset);
                }
            }

            Debug.Log($"UtilityAI: {findings} findings in {assets} reasoner assets.");
        }

        #endregion
    }
}
