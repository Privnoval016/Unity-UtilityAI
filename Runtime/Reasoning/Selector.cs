namespace UtilityAI
{
    /**
     * <summary>A decision: judge every candidate of a reasoner and of its live children without drawing, work out each
     * one's odds, then roll from the top down.</summary>
     */
    internal static class Selector<TContext, TAction, TSubject> where TAction : class
    {
        #region Public API

        public static Decision<TAction, TSubject> Decide(Reasoner<TContext, TAction, TSubject> reasoner, TContext context,
            AgentMemory memory, IRandom random, DecisionSettings<TContext, TAction> settings)
        {
            var log = memory.Log;
            var call = new Call<TContext, TAction, TSubject>
            {
                Context = context,
                Holder = HolderOf(context),
                Memory = memory,
                Settings = settings,
                Record = log.Recording ? log.Open() : null
            };
            var root = Judging<TContext, TAction, TSubject>.Evaluate(call, reasoner, null, OptionChain.Empty);
            var decision = Choosing<TContext, TAction, TSubject>.Choose(call, root, random);
            root.Release();
            if (call.Record != null) log.Publish();
            return decision;
        }

        #endregion

        #region Helpers

        private static ISubjectContext<TSubject> HolderOf(TContext context) =>
            typeof(TContext).IsValueType ? null : context as ISubjectContext<TSubject>;

        #endregion
    }
}
