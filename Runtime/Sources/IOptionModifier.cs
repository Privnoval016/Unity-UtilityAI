namespace UtilityAI
{
    /** <summary>Changes options for one call: difficulty, personality, debug forcing.</summary> */
    public interface IOptionModifier<in TContext, in TAction> where TAction : class
    {
        /** <summary>The name recorded beside what it changed.</summary> */
        string Label { get; }

        /**
         * <summary>The change to one option.</summary>
         * <param name="context">The decision's context.</param>
         * <param name="optionId">The option's full id, with its source and parent path.</param>
         * <param name="action">The option's action; null for a nested choice.</param>
         */
        OptionModification Modify(TContext context, string optionId, TAction action);
    }
}
