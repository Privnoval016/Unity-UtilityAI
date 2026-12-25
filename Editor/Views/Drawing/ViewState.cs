using System;
using System.Collections.Generic;
using UnityEditor;
using Object = UnityEngine.Object;

namespace UtilityAI.EditorTools
{
    /** <summary>What one drawer or editor keeps between draws.</summary> */
    public sealed class ViewState
    {
        #region Private Fields

        /** <summary>Keyed by the edited object and a property path, resolving to a value and the version it was made at.</summary> */
        private readonly Dictionary<(Object, string), (int, object)> _cache = new();

        /** <summary>Keyed by the edited object and a property path, resolving to whether the user left it open.</summary> */
        private readonly Dictionary<(Object, string), bool> _folds = new();

        private readonly HashSet<(Object, string)> _seeded = new();

        private static int _undos;

        #endregion

        #region Properties

        /** <summary>The width last drawn at; 0 before the first draw.</summary> */
        internal float Width { get; set; }

        /** <summary>The host's form, while a reasoner is drawn under one.</summary> */
        internal ReasonerForm Form { get; set; }

        /** <summary>The reasoner being drawn; null outside one.</summary> */
        internal ReasonerContext Reasoner { get; set; }

        #endregion

        #region Public API

        /** <summary>The cached value for a property, made again after any change to its object.</summary> */
        internal T Cached<T>(SerializedProperty property, string kind, Func<T> make)
        {
            var target = property.serializedObject.targetObject;
            var version = EditorUtility.GetDirtyCount(target) + _undos;
            var key = (target, property.propertyPath + kind);
            if (_cache.TryGetValue(key, out var held) && held.Item1 == version) return (T)held.Item2;
            var value = make();
            _cache[key] = (version, value);
            return value;
        }

        /** <summary>A section that is not serialized: as the user left it, else as given.</summary> */
        internal bool IsOpen(SerializedProperty property, string kind, bool byDefault) =>
            _folds.TryGetValue(Key(property, kind), out var open) ? open : byDefault;

        /** <summary>Keeps how the user left a section.</summary> */
        internal void SetOpen(SerializedProperty property, string kind, bool open) => _folds[Key(property, kind)] = open;

        /** <summary>Unfolds a property the first time it is seen, leaving it to the user after.</summary> */
        internal void StartOpen(SerializedProperty property)
        {
            if (_seeded.Add(Key(property, string.Empty))) property.isExpanded = true;
        }

        #endregion

        #region Helpers

        private static (Object, string) Key(SerializedProperty property, string kind) =>
            (property.serializedObject.targetObject, property.propertyPath + kind);

        [InitializeOnLoadMethod]
        private static void WatchUndo() => Undo.undoRedoPerformed += () => _undos++;

        #endregion
    }
}
