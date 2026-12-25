using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>Holds one managed reference so instantiating the holder copies the whole graph under it.</summary> */
    internal sealed class CloneHolder : ScriptableObject
    {
        #region Inspector Fields

        [SerializeReference, Tooltip("The part being copied.")]
        private object part;

        #endregion

        #region Public API

        /** <summary>A deep copy of a serializable object; asset references are kept.</summary> */
        public static object Clone(object source)
        {
            var holder = CreateInstance<CloneHolder>();
            holder.part = source;
            var copy = Instantiate(holder);
            var cloned = copy.part;
            DestroyImmediate(holder);
            DestroyImmediate(copy);
            return cloned;
        }

        #endregion
    }
}
