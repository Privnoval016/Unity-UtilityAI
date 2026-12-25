using System.Collections.Generic;

namespace UtilityAI
{
    /** <summary>One reasoner's pooled working lists within a decision.</summary> */
    internal sealed class Frame<TContext, TAction, TSubject> where TAction : class
    {
        private static readonly Stack<Frame<TContext, TAction, TSubject>> Pool = new();

        public readonly List<Gathered<TContext, TAction, TSubject>> Gathered = new();
        public readonly List<Entry<TContext, TAction, TSubject>> Entries = new();
        public readonly List<Pair<TContext, TAction, TSubject>> Pairs = new();
        public readonly List<Option<TContext, TAction, TSubject>> FromSource = new();
        public readonly List<TSubject> Collected = new();
        public readonly List<PoolSubject<TSubject>> Subjects = new();
        public readonly List<float> Weights = new();
        public Reasoner<TContext, TAction, TSubject> Reasoner;
        public Frame<TContext, TAction, TSubject> Parent;
        public OptionChain Prefix;
        public SelectionSettings Cut;
        public ChoiceOrder Order;
        public int Depth;
        public int Fallback;
        public int Held;
        public bool AnyLive;

        public bool CanAct => AnyLive || Fallback >= 0;

        #region Public API

        /** <summary>A cleared frame from the pool.</summary> */
        public static Frame<TContext, TAction, TSubject> Rent() =>
            Pool.Count > 0 ? Pool.Pop() : new Frame<TContext, TAction, TSubject>();

        /** <summary>Returns this frame and its children to the pool, holding no references.</summary> */
        public void Release()
        {
            for (var i = 0; i < Pairs.Count; i++) Pairs[i].Child?.Release();
            Gathered.Clear();
            Entries.Clear();
            Pairs.Clear();
            FromSource.Clear();
            Collected.Clear();
            Subjects.Clear();
            Weights.Clear();
            Reasoner = null;
            Parent = null;
            Prefix = null;
            Cut = null;
            Pool.Push(this);
        }

        #endregion
    }
}
