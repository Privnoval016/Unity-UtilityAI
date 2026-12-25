namespace UtilityAI
{
    /** <summary>What one decision is judged with.</summary> */
    internal struct Call<TContext, TAction, TSubject> where TAction : class
    {
        public TContext Context;
        public ISubjectContext<TSubject> Holder;
        public AgentMemory Memory;
        public DecisionSettings<TContext, TAction> Settings;
        public DecisionRecord Record;
    }
}
