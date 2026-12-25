using System;
using Extensions.Inspector;
using Extensions.Logic;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>An amount added to an option's tier while a condition holds.</summary> */
    [Serializable]
    public sealed class TierBoost<TContext> : IAuthoredBoost
    {
        #region Inspector Fields

        [SerializeReference, SubclassPicker, Tooltip("The boost applies while this holds. Empty: never.")]
        private ICondition<TContext> condition;

        [SerializeField, Tooltip("Added to the tier.")]
        private int amount = 1;

        #endregion

        #region Properties

        /** <summary>When the boost applies.</summary> */
        public ICondition<TContext> Condition { get => condition; set => condition = value; }

        /** <summary>Added to the tier.</summary> */
        public int Amount { get => amount; set => amount = value; }

        AuthoredPart IAuthoredBoost.AuthoredCondition => new(condition);

        #endregion

        #region Public API

        /** <summary>An empty boost, for serialization.</summary> */
        public TierBoost() { }

        /** <summary>A boost made in code.</summary> */
        public TierBoost(ICondition<TContext> condition, int amount)
        {
            this.condition = condition;
            this.amount = amount;
        }

        #endregion
    }
}
