using System;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>How the roll within a tier is narrowed and leaned.</summary> */
    [Serializable]
    public sealed class SelectionSettings
    {
        #region Inspector Fields

        [SerializeField, Tooltip("Which options of the winning tier enter the roll.")]
        private WithinTier withinTier;

        [SerializeField, Range(0f, 1f), Tooltip("Best Share: keep weights of at least this share of the best. 0 keeps all.")]
        private float bestShare = 0.5f;

        [SerializeField, Tooltip("Top N: keep the N heaviest and any tied with the last. 0 or less keeps all.")]
        private int topN = 1;

        [SerializeField, Min(0f), Tooltip("Multiplies the weight of the running or last committed option. 1: no lean.")]
        private float inertia = 1f;

        #endregion

        #region Properties

        /** <summary>Which options of the winning tier enter the roll.</summary> */
        public WithinTier WithinTier { get => withinTier; set => withinTier = value; }

        /** <summary>The share of the best weight needed under Best Share.</summary> */
        public float BestShare { get => bestShare; set => bestShare = value; }

        /** <summary>How many are kept under Top N.</summary> */
        public int TopN { get => topN; set => topN = value; }

        /** <summary>The multiplier on the running option, or with none running the last committed one.</summary> */
        public float Inertia { get => inertia; set => inertia = value; }

        #endregion
    }
}
