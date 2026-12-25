using System;
using System.Collections.Generic;

namespace UtilityAI
{
    /**
     * <summary>One agent's history of committed choices, which limits are judged against, and its decision log.</summary>
     * <remarks>The commit counter advances on every commit, end of a lasting action and commit of nothing.</remarks>
     */
    public sealed class AgentMemory
    {
        /** <summary>Joins a parent's id to a nested option's.</summary> */
        public const string PathSeparator = "/";

        /** <summary>One option's history, as stamps on the commit counter and the clock.</summary> */
        private sealed class State
        {
            public int Uses;
            public int Streak;
            public int SeenCommit;
            public int UseCommit;
            public int EndCommit;
            public double UseTime;
            public double EndTime;
        }

        #region Private Systems

        private readonly IClock _clock;

        #endregion

        #region Private Fields

        /** <summary>Keyed by an option's full id, resolving to its history.</summary> */
        private readonly Dictionary<string, State> _states = new();

        /** <summary>Keyed by a parent chain and a child id, resolving to the cached longer chain.</summary> */
        private readonly Dictionary<(OptionChain, string), OptionChain> _chains = new();

        /** <summary>Keyed by a prefix and an id, resolving to the cached joined id.</summary> */
        private readonly Dictionary<(string, string, string), string> _names = new();

        private double _elapsed;
        private double _sample;
        private bool _sampled;

        #endregion

        #region Properties

        /** <summary>The decisions made with this memory.</summary> */
        public DecisionLog Log { get; }

        /** <summary>How many commits have passed.</summary> */
        public int Commits { get; private set; }

        /** <summary>The last commit's chain; empty before any, or after nothing.</summary> */
        public OptionChain Last { get; private set; } = OptionChain.Empty;

        /** <summary>The lasting action under way; empty for none.</summary> */
        public OptionChain Running { get; private set; } = OptionChain.Empty;

        #endregion

        #region Public API

        /**
         * <summary>An empty history.</summary>
         * <param name="clock">For cooldowns in seconds; scaled time when null.</param>
         * <param name="log">The log to record into, to share one between memories; a new one when null.</param>
         */
        public AgentMemory(IClock clock = null, DecisionLog log = null)
        {
            _clock = clock ?? new ScaledClock();
            Log = log ?? new DecisionLog();
        }

        /** <summary>How many times an option, by full id, has been used.</summary> */
        public int TimesChosen(string optionId) => _states.TryGetValue(optionId, out var state) ? state.Uses : 0;

        /** <summary>An option's past, by full id, as readings see it.</summary> */
        public OptionHistory HistoryOf(string optionId)
        {
            if (!_states.TryGetValue(optionId, out var state)) return OptionHistory.Never;
            var commits = Commits - state.UseCommit;
            return new OptionHistory(state.Uses, commits > 0 ? commits : 0, (float)(Now() - state.UseTime));
        }

        /**
         * <summary>Records an instant action. A decision of nothing commits nothing; committing the running action ends
         * it.</summary>
         */
        public void Commit<TAction, TSubject>(in Decision<TAction, TSubject> decision) where TAction : class
        {
            var chain = decision.Chain;
            if (chain.Count == 0)
            {
                CommitNothing();
                return;
            }

            if (Running.Count > 0 && Running.Path == chain.Path)
            {
                End();
                return;
            }

            var now = Now();
            for (var i = 0; i < chain.Count; i++) Use(chain[i], now);
            Commits++;
            Last = chain;
        }

        /**
         * <summary>Makes a decision's action the running one. The running action again continues it; another ends it
         * first, keeping the levels both share. A decision of nothing changes nothing.</summary>
         */
        public void Begin<TAction, TSubject>(in Decision<TAction, TSubject> decision) where TAction : class
        {
            var chain = decision.Chain;
            if (chain.Count == 0 || Running.Path == chain.Path) return;

            var shared = 0;
            while (shared < Running.Count && shared < chain.Count && Running[shared] == chain[shared]) shared++;

            var now = Now();
            if (Running.Count > 0) Close(shared, now);
            for (var i = shared; i < chain.Count; i++) Use(chain[i], now);
            Running = chain;
        }

        /** <summary>Closes the running action; nothing when none runs.</summary> */
        public void End()
        {
            if (Running.Count == 0) return;
            Close(0, Now());
            Running = OptionChain.Empty;
        }

        /** <summary>Records that the agent did nothing of the reasoner's: streaks break and cooldowns run.</summary> */
        public void CommitNothing()
        {
            Commits++;
            Last = OptionChain.Empty;
        }

        /** <summary>Forgets everything but the log.</summary> */
        public void Reset()
        {
            _states.Clear();
            Commits = 0;
            Last = OptionChain.Empty;
            Running = OptionChain.Empty;
        }

        /** <summary>The history as plain data, times stored as ages so it restores on any clock.</summary> */
        public MemorySnapshot Capture()
        {
            var now = Now();
            var snapshot = new MemorySnapshot { Commits = Commits };
            foreach (var pair in _states)
            {
                var state = pair.Value;
                snapshot.Options.Add(new OptionSnapshot
                {
                    Id = pair.Key,
                    Uses = state.Uses,
                    Streak = state.Streak,
                    CommitsSinceSeen = Commits - state.SeenCommit,
                    CommitsSinceUse = Commits - state.UseCommit,
                    CommitsSinceEnd = Commits - state.EndCommit,
                    SecondsSinceUse = now - state.UseTime,
                    SecondsSinceEnd = now - state.EndTime
                });
            }

            snapshot.Last.AddRange(Last);
            snapshot.Running.AddRange(Running);
            return snapshot;
        }

        /** <summary>Replaces the history with a captured one.</summary> */
        public void Restore(MemorySnapshot snapshot)
        {
            if (snapshot == null) throw new ArgumentNullException(nameof(snapshot));
            var now = Now();
            Reset();
            Commits = snapshot.Commits;
            foreach (var option in snapshot.Options)
            {
                _states[option.Id] = new State
                {
                    Uses = option.Uses,
                    Streak = option.Streak,
                    SeenCommit = Commits - option.CommitsSinceSeen,
                    UseCommit = Commits - option.CommitsSinceUse,
                    EndCommit = Commits - option.CommitsSinceEnd,
                    UseTime = now - option.SecondsSinceUse,
                    EndTime = now - option.SecondsSinceEnd
                };
            }

            Last = new OptionChain(snapshot.Last.ToArray());
            Running = new OptionChain(snapshot.Running.ToArray());
        }

        #endregion

        #region Helpers

        internal OptionChain Extend(OptionChain parent, string id)
        {
            if (_chains.TryGetValue((parent, id), out var chain)) return chain;
            var keys = new string[parent.Count + 1];
            for (var i = 0; i < parent.Count; i++) keys[i] = parent[i];
            keys[parent.Count] = Under(parent, id);
            chain = new OptionChain(keys);
            _chains.Add((parent, id), chain);
            return chain;
        }

        internal string Join(string prefix, string separator, string id)
        {
            if (_names.TryGetValue((prefix, separator, id), out var joined)) return joined;
            joined = string.Concat(prefix, separator, id);
            _names.Add((prefix, separator, id), joined);
            return joined;
        }

        internal DropReason CheckLimits(OptionLimits limits, OptionChain prefix, OptionChain chain, out float left)
        {
            left = 0f;
            var key = chain.Path;
            if (IsRunning(chain)) return DropReason.None;

            if (_states.TryGetValue(key, out var state))
            {
                if (limits.PerLifetime > 0 && state.Uses >= limits.PerLifetime) return DropReason.PerLifetime;

                var fromEnd = limits.CooldownFrom == CooldownAnchor.End;
                var commitsLeft = limits.CooldownCommits - (Commits - (fromEnd ? state.EndCommit : state.UseCommit));
                if (limits.CooldownCommits > 0 && commitsLeft > 0)
                {
                    left = commitsLeft;
                    return DropReason.Cooldown;
                }

                if (limits.CooldownSeconds > 0f)
                {
                    var seconds = limits.CooldownSeconds - (Now() - (fromEnd ? state.EndTime : state.UseTime));
                    if (seconds > 0d)
                    {
                        left = (float)seconds;
                        return DropReason.CooldownSeconds;
                    }
                }

                if (limits.MostInARow > 0 && state.SeenCommit == Commits && state.Streak >= limits.MostInARow)
                    return DropReason.MostInARow;
            }

            if (limits.OnlyAfter.Count > 0 && !LastWasAny(prefix, limits.OnlyAfter)) return DropReason.OnlyAfter;
            return LastWasAny(prefix, limits.NeverAfter) ? DropReason.NeverAfter : DropReason.None;
        }

        internal bool IsRunning(OptionChain chain) => Holds(Running, chain);

        internal bool IsCurrent(OptionChain chain) => Holds(Running.Count > 0 ? Running : Last, chain);

        private static bool Holds(OptionChain holder, OptionChain chain) =>
            holder.Count >= chain.Count && holder[chain.Count - 1] == chain.Path;

        private bool LastWasAny(OptionChain prefix, List<string> ids)
        {
            for (var i = 0; i < ids.Count; i++)
                if (Last.Contains(Under(prefix, ids[i])))
                    return true;
            return false;
        }

        private string Under(OptionChain parent, string id) =>
            parent.Count == 0 ? id : Join(parent.Path, PathSeparator, id);

        private void Use(string key, double now)
        {
            if (!_states.TryGetValue(key, out var state))
            {
                state = new State();
                _states.Add(key, state);
            }

            state.Streak = state.Uses > 0 && state.SeenCommit == Commits ? state.Streak + 1 : 1;
            state.Uses++;
            state.SeenCommit = state.UseCommit = state.EndCommit = Commits + 1;
            state.UseTime = state.EndTime = now;
        }

        private void Close(int from, double now)
        {
            Commits++;
            for (var i = 0; i < Running.Count; i++)
            {
                if (!_states.TryGetValue(Running[i], out var state)) continue;
                state.SeenCommit = Commits;
                if (i < from) continue;
                state.EndCommit = Commits;
                state.EndTime = now;
            }

            Last = Running;
        }

        private double Now()
        {
            var sample = _clock.Now;
            if (_sampled && sample > _sample) _elapsed += sample - _sample;
            _sample = sample;
            _sampled = true;
            return _elapsed;
        }

        #endregion
    }
}
