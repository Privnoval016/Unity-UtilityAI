using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UtilityAI.EditorTools
{
    /** <summary>Every reasoner asset in the project, and what is wrong with each.</summary> */
    public static class ReasonerAssets
    {
        /** <summary>The finding for a type that has gone.</summary> */
        public const string MissingTypes =
            "A part's type no longer exists and reads as empty. Restore the type, or pick another.";

        #region Public API

        /** <summary>All reasoner assets.</summary> */
        public static IEnumerable<ScriptableObject> All()
        {
            foreach (var type in TypeCache.GetTypesDerivedFrom<IAuthoredReasonerAsset>())
            {
                if (type.IsAbstract || type.IsGenericTypeDefinition) continue;
                foreach (var guid in AssetDatabase.FindAssets("t:" + type.Name))
                {
                    var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AssetDatabase.GUIDToAssetPath(guid));
                    if (asset != null && type.IsInstanceOfType(asset)) yield return asset;
                }
            }
        }

        /** <summary>The object as a reasoner asset, or null.</summary> */
        public static IAuthoredReasonerAsset Of(Object target) =>
            new AuthoredPart(target).Capability<IAuthoredReasonerAsset>();

        /** <summary>The findings of one asset, missing types among them.</summary> */
        public static List<ValidationMessage> Validate(ScriptableObject asset)
        {
            var held = Of(asset);
            var messages = ReasonerValidation.Validate(held?.AuthoredReasoner);
            if (SerializationUtility.HasManagedReferencesWithMissingTypes(asset))
                messages.Insert(0, new ValidationMessage(string.Empty, MissingTypes));
            return messages;
        }

        #endregion
    }
}
