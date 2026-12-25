namespace UtilityAI
{
    /** <summary>An option with its source-qualified id.</summary> */
    internal struct Gathered<TContext, TAction, TSubject> where TAction : class
    {
        public Option<TContext, TAction, TSubject> Option;
        public string Id;
    }
}
