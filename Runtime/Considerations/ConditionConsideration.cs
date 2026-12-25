using System;
using Extensions.Inspector;
using Extensions.Logic;
using UnityEngine;

namespace UtilityAI
{
    /** <summary>One factor while a condition holds, another otherwise. A missing condition gives 1.</summary> */
    [Serializable]
    public sealed class ConditionConsideration<TContext> : IConsideration<TContext>, IConditionalConsideration
    {
        #region Inspector Fields

        [SerializeField, Tooltip("The name shown in records.")]
        private string label;

        [SerializeReference, SubclassPicker, Tooltip("The condition asked.")]
        private ICondition<TContext> condition;

        [SerializeField, Range(0f, 1f), Tooltip("The factor while the condition holds.")]
        private float whileTrue = 1f;

        [SerializeField, Range(0f, 1f), Tooltip("The factor while it does not.")]
        private float otherwise = 0.5f;

        #endregion

        #region Private Fields

        [NonSerialized] private bool _warnedCondition;

        #endregion

        #region Properties

        /** <summary>The name shown in records.</summary> */
        public string Label { get => string.IsNullOrEmpty(label) ? "Condition" : label; set => label = value; }

        string IConditionalConsideration.AuthoredLabel => label;

        AuthoredPart IConditionalConsideration.AuthoredCondition => new(condition);

        #endregion

        #region Public API

        /** <summary>An empty consideration, for serialization.</summary> */
        public ConditionConsideration() { }

        /** <summary>A factor by this condition.</summary> */
        public ConditionConsideration(ICondition<TContext> condition, float whileTrue, float otherwise)
        {
            this.condition = condition;
            this.whileTrue = whileTrue;
            this.otherwise = otherwise;
        }

        /** <summary>The factor now.</summary> */
        public float Evaluate(TContext context, OptionHistory history)
        {
            if (condition != null) return condition.Evaluate(context) ? whileTrue : otherwise;
            if (_warnedCondition) return 1f;
            _warnedCondition = true;
            Debug.LogWarning("UtilityAI: a condition consideration has no condition; it reads as 1.");
            return 1f;
        }

        #endregion
    }
}
