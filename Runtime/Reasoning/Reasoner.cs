using System;
using System.Collections.Generic;
using Extensions.Inspector;
using UnityEngine;

namespace UtilityAI
{
    /**
     * <summary>A list of options and option sources, and the choice among them. It holds no agent state, so agents share
     * it.</summary>
     */
    [Serializable]
    public class Reasoner<TContext, TAction, TSubject> : IAuthoredReasoner where TAction : class
    {
        #region Inspector Fields

        [SerializeField, Tooltip("The options, in roll order.")]
        private List<Option<TContext, TAction, TSubject>> options = new();

        [SerializeReference, SubclassPicker, Tooltip("Sources of further options, read after the options above.")]
        private List<IOptionSource<TContext, TAction, TSubject>> sources = new();

        [SerializeField, Tooltip("How the roll within a tier is narrowed.")]
        private SelectionSettings selection = new();

        [SerializeField, Tooltip("Which of the option and its subject is chosen first.")]
        private ChoiceOrder order;

        [SerializeReference, SubclassPicker, Tooltip("What each subject is worth. Empty: all equal.")]
        private ISubjectWeight<TContext, TSubject> subjectWeight;

        [SerializeReference, SubclassPicker, Tooltip("Subjects by action, for options with no Subjects of their own. Not asked under Option First.")]
        private IActionSubjects<TContext, TAction, TSubject> actionSubjects;

        #endregion

        #region Private Fields

        [NonSerialized] private bool _checked;
        [NonSerialized] private bool _warnedFallbacks;
        [NonSerialized] private bool _warnedSelfReference;
        [NonSerialized] private bool _warnedDepth;
        [NonSerialized] private bool _warnedConsideration;

        #endregion

        #region Properties

        /** <summary>The reasoner's own options.</summary> */
        public List<Option<TContext, TAction, TSubject>> Options => options ??= new List<Option<TContext, TAction, TSubject>>();

        /** <summary>The option sources, in reading order.</summary> */
        public List<IOptionSource<TContext, TAction, TSubject>> Sources =>
            sources ??= new List<IOptionSource<TContext, TAction, TSubject>>();

        /** <summary>The selection settings.</summary> */
        public SelectionSettings Selection => selection ??= new SelectionSettings();

        /** <summary>The order of choosing.</summary> */
        public ChoiceOrder Order { get => order; set => order = value; }

        /** <summary>The worth of subjects, or null for all equal.</summary> */
        public ISubjectWeight<TContext, TSubject> SubjectWeight { get => subjectWeight; set => subjectWeight = value; }

        /** <summary>Subjects by action for options with no source of their own, or null.</summary> */
        public IActionSubjects<TContext, TAction, TSubject> ActionSubjects
        {
            get => actionSubjects;
            set => actionSubjects = value;
        }

        IReadOnlyList<IAuthoredOption> IAuthoredReasoner.AuthoredOptions => Options;

        IReadOnlyList<AuthoredPart> IAuthoredReasoner.AuthoredSources => AuthoredPart.All(Sources);

        Type IAuthoredReasoner.AuthoredSourceType => typeof(IOptionSource<TContext, TAction, TSubject>);

        AuthoredPart IAuthoredReasoner.AuthoredSubjectWeight => new(subjectWeight);

        AuthoredPart IAuthoredReasoner.AuthoredActionSubjects => new(actionSubjects);

        #endregion

        #region Public API

        /**
         * <summary>Chooses an option. Commits nothing; records into the memory's log while it is recording.</summary>
         * <param name="context">What the options are judged against.</param>
         * <param name="memory">The agent's history.</param>
         * <param name="random">The rolls; drawn only between two or more.</param>
         * <param name="settings">Changes for this call, or null.</param>
         */
        public Decision<TAction, TSubject> Decide(TContext context, AgentMemory memory, IRandom random,
            DecisionSettings<TContext, TAction> settings = null)
        {
            if (memory == null) throw new ArgumentNullException(nameof(memory));
            if (random == null) throw new ArgumentNullException(nameof(random));
            return Selector<TContext, TAction, TSubject>.Decide(this, context, memory, random, settings);
        }

        /** <summary>Gives a new id to each option, nested inline ones too, whose id is empty or already taken.</summary> */
        public void AssignIds() => AssignIds(new HashSet<Reasoner<TContext, TAction, TSubject>>());

        #endregion

        #region Helpers

        internal void WarnOnce()
        {
            if (_checked) return;
            _checked = true;
            for (var i = 0; i < Options.Count; i++) WarnOption(i);
        }

        internal void WarnFallbacks()
        {
            if (_warnedFallbacks) return;
            _warnedFallbacks = true;
            Debug.LogWarning("UtilityAI: a reasoner has more than one fallback; the first is used.");
        }

        internal void WarnSelfReference()
        {
            if (_warnedSelfReference) return;
            _warnedSelfReference = true;
            Debug.LogWarning("UtilityAI: a reasoner reaches itself; the option nesting it is dropped.");
        }

        internal void WarnDepth()
        {
            if (_warnedDepth) return;
            _warnedDepth = true;
            Debug.LogWarning("UtilityAI: reasoners nest too deep; the option past the limit is dropped.");
        }

        internal void WarnMissingConsideration()
        {
            if (_warnedConsideration) return;
            _warnedConsideration = true;
            Debug.LogWarning("UtilityAI: an option has an empty consideration entry; it is skipped.");
        }

        private void WarnOption(int index)
        {
            var option = options[index];
            if (option == null)
            {
                Debug.LogWarning("UtilityAI: a reasoner has an empty option entry.");
                return;
            }

            for (var i = 0; i < index; i++)
            {
                var other = options[i];
                if (other == null) continue;
                var sharedAction = option.Action != null && ReferenceEquals(option.Action, other.Action);
                var sharedGate = option.Gate != null && ReferenceEquals(option.Gate, other.Gate);
                if (sharedAction || sharedGate)
                    Debug.LogWarning($"UtilityAI: options '{other.Label}' and '{option.Label}' share one instance.");
            }
        }

        private void AssignIds(HashSet<Reasoner<TContext, TAction, TSubject>> visited)
        {
            if (!visited.Add(this)) return;
            var taken = new HashSet<string>();
            for (var i = 0; i < Options.Count; i++)
            {
                var option = options[i];
                if (option == null) continue;
                if (string.IsNullOrEmpty(option.Id) || !taken.Add(option.Id))
                {
                    option.Id = Guid.NewGuid().ToString("N");
                    taken.Add(option.Id);
                }

                option.Child?.AssignIds(visited);
            }
        }

        #endregion
    }
}
