using System.Collections.Generic;

namespace UtilityAI
{
    /** <summary>What one call changes about a decision, at every level of nesting.</summary> */
    public sealed class DecisionSettings<TContext, TAction> where TAction : class
    {
        #region Properties

        /** <summary>Replaces each reasoner's selection settings; null keeps their own.</summary> */
        public SelectionSettings Selection { get; set; }

        /** <summary>Applied to every option, in order.</summary> */
        public List<IOptionModifier<TContext, TAction>> Modifiers { get; } = new();

        #endregion
    }
}
