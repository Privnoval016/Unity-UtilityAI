using System;
using System.Collections.Generic;
using UnityEditor;
using Object = UnityEngine.Object;

namespace UtilityAI.EditorTools
{
    /** <summary>What one drawer or editor keeps between draws.</summary> */
    internal sealed class ViewState
    {
        #region Private Fields

        /** <summary>Keyed by the edited object and a property path, resolving to a value and the version it was made at.</summary> */
        private readonly Dictionary<(Object, string), (int, object)> _cache = new();

        private static int _undos;

        #endregion

        #region Properties

        /** <summary>The width last drawn at; 0 before the first draw.</summary> */
        public float Width { get; set; }

        /** <summary>The ids limits may name in the reasoner being drawn; null outside one.</summary> */
        public List<IdChoice> Choices { get; set; }

        #endregion

        #region Public API

        /** <summary>The cached value for a property, made again after any change to its object.</summary> */
        public T Cached<T>(SerializedProperty property, string kind, Func<T> make)
        {
            var target = property.serializedObject.targetObject;
            var version = EditorUtility.GetDirtyCount(target) + _undos;
            var key = (target, property.propertyPath + kind);
            if (_cache.TryGetValue(key, out var held) && held.Item1 == version) return (T)held.Item2;
            var value = make();
            _cache[key] = (version, value);
            return value;
        }

        #endregion

        #region Helpers

        [InitializeOnLoadMethod]
        private static void WatchUndo() => Undo.undoRedoPerformed += () => _undos++;

        #endregion
    }
}
