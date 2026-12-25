namespace UtilityAI
{
    /** <summary>One option in a decision, with the run of its candidates and its mass in the roll.</summary> */
    internal struct Entry<TContext, TAction, TSubject> where TAction : class
    {
        public Option<TContext, TAction, TSubject> Option;
        public OptionChain Chain;
        public int First;
        public int Count;
        public float Mass;
        public int Reaching;
        public IActionSubjects<TContext, TAction, TSubject> ByAction;
    }
}
