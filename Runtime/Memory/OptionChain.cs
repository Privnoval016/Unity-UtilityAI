using System.Collections;
using System.Collections.Generic;

namespace UtilityAI
{
    /**
     * <summary>The full ids from a top option down through its nested choices. Each entry carries the path above it, so it
     * is a memory key on its own.</summary>
     */
    public sealed class OptionChain : IReadOnlyList<string>
    {
        #region Private Fields

        private readonly string[] _keys;

        #endregion

        #region Properties

        /** <summary>The chain of no option.</summary> */
        public static OptionChain Empty { get; } = new(new string[0]);

        /** <summary>How many levels deep.</summary> */
        public int Count => _keys.Length;

        /** <summary>The full id at a level, 0 the top.</summary> */
        public string this[int index] => _keys[index];

        /** <summary>The deepest full id; empty for <see cref="Empty"/>.</summary> */
        public string Path => _keys.Length > 0 ? _keys[_keys.Length - 1] : string.Empty;

        #endregion

        #region Public API

        /** <summary>Whether a full id is at any level.</summary> */
        public bool Contains(string key)
        {
            for (var i = 0; i < _keys.Length; i++)
                if (_keys[i] == key)
                    return true;
            return false;
        }

        /** <summary>The full ids, top first.</summary> */
        public IEnumerator<string> GetEnumerator() => ((IEnumerable<string>)_keys).GetEnumerator();

        #endregion

        #region Helpers

        internal OptionChain(string[] keys) => _keys = keys;

        IEnumerator IEnumerable.GetEnumerator() => _keys.GetEnumerator();

        #endregion
    }
}
