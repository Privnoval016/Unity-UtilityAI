using System.Collections.Generic;

namespace UtilityAI
{
    /**
     * <summary>The decision itself: judge every option of a reasoner and of its live children without drawing, narrow each
     * to what may be rolled, then roll from the top down. Working lists are pooled.</summary>
     */
    internal static class Selector<TContext, TAction, TSubject> where TAction : class
    {
        private const int MaxDepth = 8;
        private const double MaxWeight = 1e12;
        private const string SourceSeparator = ":";

        /** <summary>An option with its source-qualified id.</summary> */
        private struct Gathered
        {
            public Option<TContext, TAction, TSubject> Option;
            public string Id;
        }

        /** <summary>An option as judged in one decision.</summary> */
        private struct Candidate
        {
            public Option<TContext, TAction, TSubject> Option;
            public OptionChain Chain;
            public Frame Child;
            public CandidateRecord Record;
            public int Tier;
            public float Weight;
            public bool Live;
            public bool Forced;
            public bool Held;
            public bool Rolls;
        }

        /** <summary>One reasoner's working lists within a decision.</summary> */
        private sealed class Frame
        {
            public readonly List<Gathered> Gathered = new();
            public readonly List<Candidate> Candidates = new();
            public readonly List<Option<TContext, TAction, TSubject>> FromSource = new();
            public Reasoner<TContext, TAction, TSubject> Reasoner;
            public Frame Parent;
            public OptionChain Prefix;
            public int Depth;
            public int Fallback;
            public int Held;
            public int Rolled;
            public float Total;

            public bool CanAct => Rolled > 0 || Fallback >= 0;
        }

        /** <summary>What one decision is judged with.</summary> */
        private struct Call
        {
            public TContext Context;
            public AgentMemory Memory;
            public DecisionSettings<TContext, TAction> Settings;
            public DecisionRecord Record;
        }

        #region Private Fields

        private static readonly Stack<Frame> Pool = new();

        #endregion

        #region Public API

        public static Decision<TAction, TSubject> Decide(Reasoner<TContext, TAction, TSubject> reasoner, TContext context,
            AgentMemory memory, IRandom random, DecisionSettings<TContext, TAction> settings)
        {
            var log = memory.Log;
            var call = new Call
            {
                Context = context,
                Memory = memory,
                Settings = settings,
                Record = log.Recording ? log.Open() : null
            };
            var root = Evaluate(call, reasoner, null, OptionChain.Empty);
            var decision = Choose(call, root, random);
            Release(root);
            if (call.Record != null) log.Publish();
            return decision;
        }

        #endregion

        #region Helpers

        private static Frame Evaluate(in Call call, Reasoner<TContext, TAction, TSubject> reasoner, Frame parent,
            OptionChain prefix)
        {
            var frame = Pool.Count > 0 ? Pool.Pop() : new Frame();
            frame.Reasoner = reasoner;
            frame.Parent = parent;
            frame.Prefix = prefix;
            frame.Depth = parent == null ? 1 : parent.Depth + 1;
            frame.Fallback = -1;
            reasoner.WarnOnce();
            Gather(call, frame);

            var fallbackSeen = false;
            for (var i = 0; i < frame.Gathered.Count; i++)
            {
                var gathered = frame.Gathered[i];
                var isFallback = gathered.Option != null && gathered.Option.IsFallback;
                if (isFallback && fallbackSeen) reasoner.WarnFallbacks();
                Judge(call, frame, gathered, isFallback && !fallbackSeen);
                fallbackSeen |= isFallback;
            }

            Narrow(call, frame);
            return frame;
        }

        private static void Gather(in Call call, Frame frame)
        {
            var own = frame.Reasoner.Options;
            for (var i = 0; i < own.Count; i++)
                frame.Gathered.Add(new Gathered { Option = own[i], Id = own[i]?.Id ?? string.Empty });

            var sources = frame.Reasoner.Sources;
            for (var i = 0; i < sources.Count; i++)
            {
                var source = sources[i];
                if (source == null)
                {
                    frame.Gathered.Add(new Gathered { Id = string.Empty });
                    continue;
                }

                frame.FromSource.Clear();
                source.Collect(call.Context, frame.FromSource);
                for (var j = 0; j < frame.FromSource.Count; j++) Merge(call, frame, source.Id, frame.FromSource[j]);
            }
        }

        private static void Merge(in Call call, Frame frame, string sourceId, Option<TContext, TAction, TSubject> option)
        {
            var id = option == null ? string.Empty : call.Memory.Join(sourceId, SourceSeparator, option.Id);
            if (option != null)
                for (var i = 0; i < frame.Gathered.Count; i++)
                    if (frame.Gathered[i].Option != null && frame.Gathered[i].Id == id)
                        return;

            frame.Gathered.Add(new Gathered { Option = option, Id = id });
        }

        private static void Judge(in Call call, Frame frame, in Gathered gathered, bool isFallback)
        {
            var option = gathered.Option;
            var record = call.Record?.AddCandidate(frame.Depth);
            if (option == null)
            {
                if (record != null) record.Drop = DropReason.MissingEntry;
                return;
            }

            var candidate = new Candidate
            {
                Option = option,
                Chain = call.Memory.Extend(frame.Prefix, gathered.Id),
                Record = record
            };

            var boost = Boost(call, option);
            var modifiedWeight = (double)option.Weight;
            var finite = IsFinite(option.Weight);
            var tierShift = 0;
            var disabled = false;
            var modifiers = call.Settings?.Modifiers;
            for (var i = 0; modifiers != null && i < modifiers.Count; i++)
            {
                var modifier = modifiers[i];
                if (modifier == null) continue;
                var change = modifier.Modify(call.Context, candidate.Chain.Path, option.Action);
                if (change.IsNone) continue;
                finite &= IsFinite(change.WeightMultiplier);
                modifiedWeight *= change.WeightMultiplier;
                tierShift += change.TierShift;
                disabled |= change.Disables;
                candidate.Forced |= change.Forces;
                record?.Modifiers.Add(new ModifierRecord(modifier.Label, change));
            }

            candidate.Tier = option.Tier + boost + tierShift;

            var drop = DropReason.None;
            var left = 0f;
            var factor = 1d;
            var inertia = 1f;
            if (disabled)
            {
                drop = DropReason.Disabled;
                candidate.Forced = false;
            }
            else if (!isFallback && !candidate.Forced)
            {
                drop = Bar(call, frame, candidate, out left);
            }

            if (drop == DropReason.None && !isFallback)
            {
                factor = Factors(call, frame, candidate, ref finite);
                if (!candidate.Forced) inertia = Inertia(call, frame, candidate.Chain);
                finite &= IsFinite(inertia);
            }

            candidate.Weight = finite ? Clamp(modifiedWeight * factor * inertia) : 0f;
            if (drop == DropReason.None && !isFallback && !candidate.Forced)
            {
                if (!finite) drop = DropReason.NonFiniteWeight;
                else if (candidate.Weight <= 0f) drop = DropReason.ZeroWeight;
            }

            if (drop == DropReason.None) drop = Open(call, frame, ref candidate);

            if (candidate.Forced && candidate.Weight <= 0f) candidate.Weight = 1f;
            candidate.Live = drop == DropReason.None && (!isFallback || candidate.Forced);
            candidate.Held = candidate.Live && IsHeld(call, candidate);
            if (isFallback && drop == DropReason.None) frame.Fallback = frame.Candidates.Count;
            if (record != null)
            {
                Write(record, candidate, boost, drop, left);
                record.Factor = (float)factor;
                record.Inertia = inertia;
            }

            frame.Candidates.Add(candidate);
        }

        private static DropReason Bar(in Call call, Frame frame, in Candidate candidate, out float left)
        {
            left = 0f;
            var option = candidate.Option;
            if (option.Gate != null && !option.Gate.Evaluate(call.Context)) return DropReason.GateFalse;
            return call.Memory.CheckLimits(option.Limits, frame.Prefix, candidate.Chain, out left);
        }

        private static double Factors(in Call call, Frame frame, in Candidate candidate, ref bool finite)
        {
            var considerations = candidate.Option.Considerations;
            if (considerations.Count == 0) return 1d;

            var history = call.Memory.HistoryOf(candidate.Chain.Path);
            var product = 1d;
            for (var i = 0; i < considerations.Count; i++)
            {
                var consideration = considerations[i];
                if (consideration == null)
                {
                    frame.Reasoner.WarnMissingConsideration();
                    candidate.Record?.Factors.Add(new FactorRecord("Missing consideration", 1f));
                    continue;
                }

                var value = consideration.Evaluate(call.Context, history);
                if (IsFinite(value)) value = value < 0f ? 0f : value > 1f ? 1f : value;
                else
                {
                    finite = false;
                    value = 0f;
                }

                product *= value;
                candidate.Record?.Factors.Add(new FactorRecord(consideration.Label, value));
            }

            return product;
        }

        private static float Inertia(in Call call, Frame frame, OptionChain chain)
        {
            if (!call.Memory.IsCurrent(chain)) return 1f;
            return (call.Settings?.Selection ?? frame.Reasoner.Selection).Inertia;
        }

        private static bool IsHeld(in Call call, in Candidate candidate)
        {
            if (!call.Memory.IsRunning(candidate.Chain)) return false;
            if (candidate.Child != null && candidate.Child.Held >= 0) return true;
            var time = candidate.Option.CommitTime;
            return time > 0f && call.Memory.HistoryOf(candidate.Chain.Path).SecondsSinceChosen < time;
        }

        private static DropReason Open(in Call call, Frame frame, ref Candidate candidate)
        {
            var child = candidate.Option.ResolveChild();
            if (child == null) return candidate.Option.Action == null ? DropReason.MissingEntry : DropReason.None;

            for (var above = frame; above != null; above = above.Parent)
            {
                if (!ReferenceEquals(above.Reasoner, child)) continue;
                frame.Reasoner.WarnSelfReference();
                return DropReason.SelfReference;
            }

            if (frame.Depth >= MaxDepth)
            {
                frame.Reasoner.WarnDepth();
                return DropReason.TooDeep;
            }

            var opened = Evaluate(call, child, frame, candidate.Chain);
            if (opened.CanAct)
            {
                candidate.Child = opened;
                return DropReason.None;
            }

            Release(opened);
            return DropReason.EmptyChild;
        }

        private static int Boost(in Call call, Option<TContext, TAction, TSubject> option)
        {
            var total = 0;
            var boosts = option.TierBoosts;
            for (var i = 0; i < boosts.Count; i++)
            {
                var boost = boosts[i];
                if (boost?.Condition != null && boost.Condition.Evaluate(call.Context)) total += boost.Amount;
            }

            return total;
        }

        private static void Write(CandidateRecord record, in Candidate candidate, int boost, DropReason drop, float left)
        {
            record.OptionId = candidate.Chain.Path;
            record.Label = candidate.Option.Label;
            record.IsFallback = candidate.Option.IsFallback;
            record.BaseTier = candidate.Option.Tier;
            record.TierBoost = boost;
            record.Tier = candidate.Tier;
            record.BaseWeight = candidate.Option.Weight;
            record.FinalWeight = candidate.Weight;
            record.Drop = drop;
            record.DropAmount = left;
        }

        private static void Narrow(in Call call, Frame frame)
        {
            var list = frame.Candidates;
            var forced = false;
            var top = int.MinValue;
            for (var i = 0; i < list.Count; i++)
            {
                if (!list[i].Live) continue;
                forced |= list[i].Forced;
                if (list[i].Tier > top) top = list[i].Tier;
            }

            frame.Held = -1;
            for (var i = 0; !forced && frame.Held < 0 && i < list.Count; i++)
                if (list[i].Held && list[i].Tier == top)
                    frame.Held = i;

            var best = 0f;
            for (var i = 0; i < list.Count; i++)
            {
                var candidate = list[i];
                candidate.Rolls = candidate.Live && (forced ? candidate.Forced
                    : frame.Held >= 0 ? i == frame.Held : candidate.Tier == top);
                if (candidate.Rolls && candidate.Weight > best) best = candidate.Weight;
                list[i] = candidate;
            }

            if (frame.Held >= 0 && list[frame.Held].Record != null) list[frame.Held].Record.Held = true;
            if (!forced && frame.Held < 0) Cut(call.Settings?.Selection ?? frame.Reasoner.Selection, list, best);

            frame.Rolled = 0;
            frame.Total = 0f;
            for (var i = 0; i < list.Count; i++)
            {
                if (!list[i].Rolls) continue;
                frame.Rolled++;
                frame.Total += list[i].Weight;
            }

            for (var i = 0; i < list.Count; i++)
                if (list[i].Record != null && list[i].Rolls)
                    list[i].Record.Odds = list[i].Weight / frame.Total;

            if (frame.Rolled == 0 && frame.Fallback >= 0 && list[frame.Fallback].Record != null)
                list[frame.Fallback].Record.Odds = 1f;
        }

        private static void Cut(SelectionSettings selection, List<Candidate> list, float best)
        {
            if (selection.WithinTier == WithinTier.All) return;
            var share = selection.BestShare > 1f ? 1f : selection.BestShare;
            var threshold = share * best;
            for (var i = 0; i < list.Count; i++)
            {
                var candidate = list[i];
                if (!candidate.Rolls) continue;
                if (selection.WithinTier == WithinTier.BestShare) candidate.Rolls = candidate.Weight >= threshold;
                else if (selection.TopN > 0) candidate.Rolls = Heavier(list, candidate.Tier, candidate.Weight) < selection.TopN;
                list[i] = candidate;
            }
        }

        private static int Heavier(List<Candidate> list, int tier, float weight)
        {
            var count = 0;
            for (var i = 0; i < list.Count; i++)
                if (list[i].Live && list[i].Tier == tier && list[i].Weight > weight)
                    count++;
            return count;
        }

        private static Decision<TAction, TSubject> Choose(in Call call, Frame frame, IRandom random)
        {
            var kind = DecisionKind.Chosen;
            while (true)
            {
                int index;
                if (frame.Rolled == 0)
                {
                    if (frame.Fallback < 0) return Answer(call, DecisionKind.Nothing, null, OptionChain.Empty, null);
                    index = frame.Fallback;
                    kind = DecisionKind.Fallback;
                }
                else
                {
                    index = Pick(call, frame, random);
                }

                var candidate = frame.Candidates[index];
                if (candidate.Child == null)
                    return Answer(call, kind, candidate.Option.Action, candidate.Chain, candidate.Option.Label);
                frame = candidate.Child;
            }
        }

        private static int Pick(in Call call, Frame frame, IRandom random)
        {
            var list = frame.Candidates;
            var target = 0f;
            if (frame.Rolled > 1)
            {
                var roll = random.Roll();
                call.Record?.Draws.Add(new DrawRecord(DrawPurpose.Option, frame.Depth, roll));
                if (!(roll > 0f)) roll = 0f;
                if (roll > 1f) roll = 1f;
                target = roll * frame.Total;
            }

            var sum = 0f;
            var last = -1;
            for (var i = 0; i < list.Count; i++)
            {
                if (!list[i].Rolls) continue;
                last = i;
                sum += list[i].Weight;
                if (target < sum) break;
            }

            return last;
        }

        private static Decision<TAction, TSubject> Answer(in Call call, DecisionKind kind, TAction action,
            OptionChain chain, string label)
        {
            if (call.Record != null)
            {
                call.Record.Kind = kind;
                call.Record.ChosenId = chain.Count > 0 ? chain.Path : null;
                call.Record.ChosenLabel = label;
            }

            return new Decision<TAction, TSubject>(kind, action, default, chain, call.Record);
        }

        private static void Release(Frame frame)
        {
            for (var i = 0; i < frame.Candidates.Count; i++)
                if (frame.Candidates[i].Child != null)
                    Release(frame.Candidates[i].Child);

            frame.Candidates.Clear();
            frame.Gathered.Clear();
            frame.FromSource.Clear();
            frame.Reasoner = null;
            frame.Parent = null;
            frame.Prefix = null;
            Pool.Push(frame);
        }

        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

        private static float Clamp(double weight)
        {
            if (!(weight > 0d)) return 0f;
            return (float)(weight < MaxWeight ? weight : MaxWeight);
        }

        #endregion
    }
}
