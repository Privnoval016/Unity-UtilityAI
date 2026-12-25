using System;
using System.Collections.Generic;
using UnityEngine;

namespace UtilityAI
{
    /**
     * <summary>What an option's own history bars it from. Zero and empty mean no limit. The running action is exempt.</summary>
     */
    [Serializable]
    public sealed class OptionLimits
    {
        #region Inspector Fields

        [SerializeField, Min(0), Tooltip("Most uses until the memory is reset. 0: no limit.")]
        private int perLifetime;

        [SerializeField, Min(0), Tooltip("Commits of anything that must pass before it is usable again. 0: none.")]
        private int cooldownCommits;

        [SerializeField, Min(0f), Tooltip("Seconds on the memory's clock before it is usable again. 0: none.")]
        private float cooldownSeconds;

        [SerializeField, Tooltip("For a lasting action, whether cooldowns count from its beginning or its end.")]
        private CooldownAnchor cooldownFrom;

        [SerializeField, Min(0), Tooltip("Most commits in a row. 0: no limit.")]
        private int mostInARow;

        [SerializeField, Tooltip("Usable only when the last commit was one of these option ids. Empty: any.")]
        private List<string> onlyAfter = new();

        [SerializeField, Tooltip("Not usable when the last commit was one of these option ids.")]
        private List<string> neverAfter = new();

        #endregion

        #region Properties

        /** <summary>Most uses per lifetime of the memory; 0 for no limit.</summary> */
        public int PerLifetime { get => perLifetime; set => perLifetime = value; }

        /** <summary>Cooldown in commits.</summary> */
        public int CooldownCommits { get => cooldownCommits; set => cooldownCommits = value; }

        /** <summary>Cooldown in clock seconds.</summary> */
        public float CooldownSeconds { get => cooldownSeconds; set => cooldownSeconds = value; }

        /** <summary>What cooldowns count from.</summary> */
        public CooldownAnchor CooldownFrom { get => cooldownFrom; set => cooldownFrom = value; }

        /** <summary>Most commits in a row; 0 for no limit.</summary> */
        public int MostInARow { get => mostInARow; set => mostInARow = value; }

        /** <summary>Ids the last commit must be among.</summary> */
        public List<string> OnlyAfter => onlyAfter ??= new List<string>();

        /** <summary>Ids the last commit must not be among.</summary> */
        public List<string> NeverAfter => neverAfter ??= new List<string>();

        #endregion
    }
}
