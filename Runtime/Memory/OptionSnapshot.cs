using System;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>One option's history, as ages from the moment of capture.</summary> */
    [Serializable]
    public sealed class OptionSnapshot
    {
        #region Properties

        /** <summary>The option's full id.</summary> */
        [field: SerializeField, Tooltip("The option's full id.")]
        public string Id { get; set; }

        /** <summary>Times used.</summary> */
        [field: SerializeField, Tooltip("Times used.")]
        public int Uses { get; set; }

        /** <summary>Uses in a row.</summary> */
        [field: SerializeField, Tooltip("Uses in a row.")]
        public int Streak { get; set; }

        /** <summary>Commits since it was last part of one.</summary> */
        [field: SerializeField, Tooltip("Commits since it was last part of one.")]
        public int CommitsSinceSeen { get; set; }

        /** <summary>Commits since its last use began.</summary> */
        [field: SerializeField, Tooltip("Commits since its last use began.")]
        public int CommitsSinceUse { get; set; }

        /** <summary>Commits since its last use ended.</summary> */
        [field: SerializeField, Tooltip("Commits since its last use ended.")]
        public int CommitsSinceEnd { get; set; }

        /** <summary>Seconds since its last use began.</summary> */
        [field: SerializeField, Tooltip("Seconds since its last use began.")]
        public double SecondsSinceUse { get; set; }

        /** <summary>Seconds since its last use ended.</summary> */
        [field: SerializeField, Tooltip("Seconds since its last use ended.")]
        public double SecondsSinceEnd { get; set; }

        #endregion
    }
}
