using System;
using System.Collections.Generic;

namespace UtilityAI
{
    /** <summary>One authored piece of a reasoner, of whatever type, or nothing.</summary> */
    public readonly struct AuthoredPart
    {
        #region Private Fields

        private readonly object _part;

        #endregion

        #region Properties

        /** <summary>Whether there is a piece.</summary> */
        public bool IsSet => _part != null;

        /** <summary>The piece's concrete type, for naming it; null when unset.</summary> */
        public Type Type => _part?.GetType();

        #endregion

        #region Public API

        /** <summary>Wraps a piece; null is unset.</summary> */
        public AuthoredPart(object part) => _part = part;

        /** <summary>Whether both hold the very same instance. Unset parts are never the same.</summary> */
        public bool SameAs(AuthoredPart other) => _part != null && ReferenceEquals(_part, other._part);

        /** <summary>The piece as an optional capability, or null when it does not have it.</summary> */
        public T Capability<T>() where T : class => _part as T;

        /** <summary>Wraps every entry of a list, keeping empty ones.</summary> */
        public static IReadOnlyList<AuthoredPart> All<T>(IReadOnlyList<T> entries) where T : class
        {
            var parts = new AuthoredPart[entries.Count];
            for (var i = 0; i < parts.Length; i++) parts[i] = new AuthoredPart(entries[i]);
            return parts;
        }

        #endregion
    }
}
