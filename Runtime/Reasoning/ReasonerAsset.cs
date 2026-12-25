using UnityEngine;

namespace UtilityAI
{
    /** <summary>A reasoner shared as an asset. A game closes the type with its own context and action.</summary> */
    public abstract class ReasonerAsset<TContext, TAction, TSubject> : ScriptableObject, IAuthoredReasonerAsset
        where TAction : class
    {
        #region Inspector Fields

        [SerializeField, Tooltip("The shared reasoner.")]
        private Reasoner<TContext, TAction, TSubject> reasoner = new();

        #endregion

        #region Properties

        /** <summary>The shared reasoner.</summary> */
        public Reasoner<TContext, TAction, TSubject> Reasoner => reasoner ??= new Reasoner<TContext, TAction, TSubject>();

        IAuthoredReasoner IAuthoredReasonerAsset.AuthoredReasoner => Reasoner;

        #endregion

        #region MonoBehaviour Callbacks

        protected virtual void OnValidate() => Reasoner.AssignIds();

        #endregion
    }
}
