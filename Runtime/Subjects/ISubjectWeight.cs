namespace UtilityAI
{
    /** <summary>What a subject is worth to the agent. Negative and non-finite worth counts as 0.</summary> */
    public interface ISubjectWeight<in TContext, in TSubject>
    {
        /** <summary>The worth of the subject now.</summary> */
        float Weigh(TContext context, TSubject subject);
    }
}
