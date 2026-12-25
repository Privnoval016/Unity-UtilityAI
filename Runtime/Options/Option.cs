using System;
using System.Collections.Generic;
using Extensions.Inspector;
using Extensions.Logic;
using UnityEngine;

namespace UtilityAI
{
    /**
     * <summary>One thing a reasoner can choose: when it may be chosen, how much it is wanted, and either an action or a
     * nested reasoner.</summary>
     * <typeparam name="TContext">What a decision is judged against.</typeparam>
     * <typeparam name="TAction">What an option does.</typeparam>
     * <typeparam name="TSubject">What an action can act on; <see cref="NoSubject"/> for none.</typeparam>
     */
    [Serializable]
    public sealed class Option<TContext, TAction, TSubject> : IAuthoredOption where TAction : class
    {
        #region Inspector Fields

        [SerializeField, Tooltip("The stable key memory and limits use. Unique in its reasoner.")]
        private string id;

        [SerializeField, Tooltip("The name shown in records.")]
        private string label;

        [SerializeReference, SubclassPicker, Tooltip("The option may be chosen only while this holds. Empty: always.")]
        private ICondition<TContext> gate;

        [SerializeField, Tooltip("A higher tier with anything usable is always taken over a lower one.")]
        private int tier;

        [SerializeField, Tooltip("Amounts added to the tier while their condition holds.")]
        private List<TierBoost<TContext>> tierBoosts = new();

        [SerializeField, Min(0f), Tooltip("The share of the roll within a tier. 0 is never chosen.")]
        private float weight = 1f;

        [SerializeReference, SubclassPicker, Tooltip("Factors multiplied into the weight.")]
        private List<IConsideration<TContext>> considerations = new();

        [SerializeField, Min(0f), Tooltip("Seconds a lasting action is held against its own tier. 0: not held.")]
        private float commitTime;

        [SerializeReference, SubclassPicker, Tooltip("What the option can act on. Empty: it takes no subject.")]
        private ISubjectSource<TContext, TSubject> subjects;

        [SerializeReference, SubclassPicker, Tooltip("What each subject is worth here. Empty: the reasoner's.")]
        private ISubjectWeight<TContext, TSubject> subjectWeight;

        [SerializeField, Tooltip("Under Option First, take the best subject or roll among them.")]
        private SubjectStep subjectStep;

        [SerializeField, Tooltip("When the option is barred by its own history.")]
        private OptionLimits limits = new();

        [SerializeField, Tooltip("Chosen only when nothing else is usable, ignoring the gate, the limits and the weight.")]
        private bool isFallback;

        [SerializeReference, SubclassPicker, Tooltip("What the option does. Ignored while a child is set.")]
        private TAction action;

        [SerializeReference, SubclassPicker, Tooltip("A nested choice made when this option wins.")]
        private Reasoner<TContext, TAction, TSubject> child;

        [SerializeField, Tooltip("A shared nested choice; used over the inline child.")]
        private ReasonerAsset<TContext, TAction, TSubject> childAsset;

        #endregion

        #region Properties

        /** <summary>The stable key memory and limits use.</summary> */
        public string Id { get => id; set => id = value; }

        /** <summary>The name shown in records; the id when none is written.</summary> */
        public string Label { get => string.IsNullOrEmpty(label) ? id : label; set => label = value; }

        /** <summary>The condition under which the option may be chosen; null always.</summary> */
        public ICondition<TContext> Gate { get => gate; set => gate = value; }

        /** <summary>The base tier.</summary> */
        public int Tier { get => tier; set => tier = value; }

        /** <summary>Conditional amounts added to the tier.</summary> */
        public List<TierBoost<TContext>> TierBoosts => tierBoosts ??= new List<TierBoost<TContext>>();

        /** <summary>The base weight.</summary> */
        public float Weight { get => weight; set => weight = value; }

        /** <summary>The factors on the weight.</summary> */
        public List<IConsideration<TContext>> Considerations => considerations ??= new List<IConsideration<TContext>>();

        /** <summary>Seconds the running action is held, from its beginning.</summary> */
        public float CommitTime { get => commitTime; set => commitTime = value; }

        /** <summary>Lists what the option can act on; null for none.</summary> */
        public ISubjectSource<TContext, TSubject> Subjects { get => subjects; set => subjects = value; }

        /** <summary>The option's own subject worth, or null for the reasoner's.</summary> */
        public ISubjectWeight<TContext, TSubject> SubjectWeight { get => subjectWeight; set => subjectWeight = value; }

        /** <summary>How Option First picks among the subjects.</summary> */
        public SubjectStep SubjectStep { get => subjectStep; set => subjectStep = value; }

        /** <summary>The limits from the option's history.</summary> */
        public OptionLimits Limits => limits ??= new OptionLimits();

        /** <summary>Whether the option answers only when nothing else can.</summary> */
        public bool IsFallback { get => isFallback; set => isFallback = value; }

        /** <summary>What the option does.</summary> */
        public TAction Action { get => action; set => action = value; }

        /** <summary>The inline nested reasoner, or null.</summary> */
        public Reasoner<TContext, TAction, TSubject> Child { get => child; set => child = value; }

        /** <summary>The shared nested reasoner asset, or null.</summary> */
        public ReasonerAsset<TContext, TAction, TSubject> ChildAsset { get => childAsset; set => childAsset = value; }

        Type IAuthoredOption.AuthoredChildAssetType => typeof(ReasonerAsset<TContext, TAction, TSubject>);

        AuthoredPart IAuthoredOption.AuthoredGate => new(gate);

        AuthoredPart IAuthoredOption.AuthoredAction => new(action);

        IAuthoredReasoner IAuthoredOption.AuthoredChild => child;

        IAuthoredReasoner IAuthoredOption.AuthoredChildAsset => childAsset != null ? childAsset.Reasoner : null;

        IReadOnlyList<IAuthoredBoost> IAuthoredOption.AuthoredBoosts => TierBoosts;

        IReadOnlyList<AuthoredPart> IAuthoredOption.AuthoredConsiderations => AuthoredPart.All(Considerations);

        AuthoredPart IAuthoredOption.AuthoredSubjects => new(subjects);

        AuthoredPart IAuthoredOption.AuthoredSubjectWeight => new(subjectWeight);

        #endregion

        #region Public API

        /** <summary>An empty option, for serialization.</summary> */
        public Option() { }

        /** <summary>An option made in code.</summary> */
        public Option(string id, TAction action = null)
        {
            this.id = id;
            this.action = action;
        }

        /** <summary>The reasoner this option nests (the asset's over the inline one), or null.</summary> */
        public Reasoner<TContext, TAction, TSubject> ResolveChild() => childAsset != null ? childAsset.Reasoner : child;

        #endregion
    }
}
