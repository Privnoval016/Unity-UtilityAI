using System;
using System.Collections.Generic;
using Extensions.EditorTools;
using UnityEditor;

namespace UtilityAI.EditorTools
{
    /** <summary>Whether a picker would have anything to offer, so an empty one can be left out.</summary> */
    public static class Pickable
    {
        /** <summary>Keyed by a reference field's type, resolving to whether any type can be made for it.</summary> */
        private static readonly Dictionary<Type, bool> References = new();

        /** <summary>Keyed by an asset field's type, resolving to whether any asset type derives from it.</summary> */
        private static readonly Dictionary<Type, bool> Assets = new();

        #region Public API

        /** <summary>Whether a serialize-reference field of this type has a type to offer; true when unknown.</summary> */
        public static bool Reference(Type type)
        {
            if (type == null) return true;
            if (!References.TryGetValue(type, out var any)) References[type] = any = SubclassTypes.For(type).Count > 0;
            return any;
        }

        /** <summary>Whether an asset field of this type has an asset type to hold; true when unknown.</summary> */
        public static bool Asset(Type type)
        {
            if (type == null) return true;
            if (Assets.TryGetValue(type, out var any)) return any;
            foreach (var derived in TypeCache.GetTypesDerivedFrom(type))
            {
                if (derived.IsAbstract || derived.IsGenericTypeDefinition) continue;
                any = true;
                break;
            }

            return Assets[type] = any;
        }

        /** <summary>Whether a managed reference property holds something or could.</summary> */
        public static bool Offers(SerializedProperty property) =>
            property.managedReferenceValue != null
            || Reference(SubclassTypes.FromManagedReferenceName(property.managedReferenceFieldTypename));

        #endregion
    }
}
