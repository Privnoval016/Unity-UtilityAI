using System.Collections.Generic;

namespace UtilityAI
{
    /**
     * <summary>Lists what an option can act on now. The same situation must list the same subjects in the same order;
     * equal ones are merged and null ones skipped.</summary>
     */
    public interface ISubjectSource<in TContext, TSubject>
    {
        /** <summary>Adds the subjects to the list.</summary> */
        void Collect(TContext context, List<TSubject> subjects);
    }
}
