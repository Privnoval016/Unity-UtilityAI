namespace UtilityAI
{
    /** <summary>One candidate as judged: an option on one subject, or on none.</summary> */
    internal struct Pair<TContext, TAction, TSubject> where TAction : class
    {
        public TSubject Subject;
        public bool HasSubject;
        public Frame<TContext, TAction, TSubject> Child;
        public CandidateRecord Record;
        public DropReason Drop;
        public int Tier;
        public float Weight;
        public float Worth;
        public float PoolWorth;
        public float Share;
        public float Odds;
        public bool Live;
        public bool Forced;
        public bool Held;
        public bool In;
    }
}
