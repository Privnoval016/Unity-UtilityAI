using UnityEditor;

namespace UtilityAI.EditorTools
{
    /** <summary>The authored object behind a property, for reading only.</summary> */
    public static class AuthoredModel
    {
        #region Public API

        /** <summary>A managed reference's instance, or a copy of a value held by its parent; null when it is not one.</summary> */
        public static T Of<T>(SerializedProperty property) where T : class =>
            new AuthoredPart(property.propertyType == SerializedPropertyType.ManagedReference
                ? property.managedReferenceValue
                : property.boxedValue).Capability<T>();

        #endregion
    }
}
