using System.Collections.Generic;

namespace UtilityAI
{
    /**
     * <summary>Optional on a reasoner: the subjects an option takes because of its action, for options with no subject
     * source of their own. Asked only where the reasoner chooses by subject (not Option First). The same situation must list the same subjects in the same order; equal ones are merged and
     * null ones skipped.</summary>
     */
    public interface IActionSubjects<in TContext, in TAction, TSubject> where TAction : class
    {
        /** <summary>Adds what the action can act on now; false when the action takes no subject at all.</summary> */
        bool Collect(TContext context, TAction action, List<TSubject> subjects);

        /** <summary>What a subject is worth to this action. Negative and non-finite worth counts as 0.</summary> */
        float Worth(TContext context, TAction action, TSubject subject);
    }
}
