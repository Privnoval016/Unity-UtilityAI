namespace UtilityAI
{
    /**
     * <summary>A context that can hold the subject being judged. It is set around each candidate's gate, considerations,
     * boosts, modifiers and nested choice, and restored afterwards. A context implementing it must be a class.</summary>
     */
    public interface ISubjectContext<TSubject>
    {
        /** <summary>The subject being judged.</summary> */
        TSubject Subject { get; set; }
    }
}
