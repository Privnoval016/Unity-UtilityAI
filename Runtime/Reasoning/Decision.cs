namespace UtilityAI
{
    /** <summary>A reasoner's answer. Making one changes nothing; the caller commits it to the agent's memory.</summary> */
    public readonly struct Decision<TAction, TSubject> where TAction : class
    {
        #region Private Fields

        private readonly OptionChain _chain;

        #endregion

        #region Properties

        /** <summary>Chosen, the fallback (at any level) or nothing.</summary> */
        public DecisionKind Kind { get; }

        /** <summary>The winning action; null for nothing.</summary> */
        public TAction Action { get; }

        /** <summary>What the action acts on.</summary> */
        public TSubject Subject { get; }

        /** <summary>The ids from the top option down to the winner; empty for nothing.</summary> */
        public OptionChain Chain => _chain ?? OptionChain.Empty;

        /** <summary>The top option's id; null for nothing.</summary> */
        public string OptionId => Chain.Count > 0 ? Chain[0] : null;

        /** <summary>Why, or null when recording is off. Valid until the log's ring wraps.</summary> */
        public DecisionRecord Record { get; }

        #endregion

        #region Public API

        /** <summary>An answer.</summary> */
        public Decision(DecisionKind kind, TAction action, TSubject subject, OptionChain chain, DecisionRecord record)
        {
            Kind = kind;
            Action = action;
            Subject = subject;
            _chain = chain;
            Record = record;
        }

        #endregion
    }
}
