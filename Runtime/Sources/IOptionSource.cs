using System.Collections.Generic;

namespace UtilityAI
{
    /**
     * <summary>Contributes options to a reasoner at decision time. The same situation must list the same options in the
     * same order, each with a non-empty id.</summary>
     */
    public interface IOptionSource<TContext, TAction, TSubject> where TAction : class
    {
        /** <summary>Prefixes the ids of the contributed options.</summary> */
        string Id { get; }

        /** <summary>Adds the options offered now to the list.</summary> */
        void Collect(TContext context, List<Option<TContext, TAction, TSubject>> options);
    }
}
