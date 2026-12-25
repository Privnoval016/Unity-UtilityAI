using System.Collections.Generic;

namespace UtilityAI
{
    /**
     * <summary>A decision: judge every candidate of a reasoner and of its live children without drawing, work out each
     * one's odds, then roll from the top down.</summary>
     */
    internal static class Selector<TContext, TAction, TSubject> where TAction : class
    {
        private const int MaxDepth = 8;
        private const double MaxWeight = 1e12;
        private const string SourceSeparator = ":";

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
            var root = Evaluate(call, reasoner, null, OptionChain.Empty);
            var decision = Choosing<TContext, TAction, TSubject>.Choose(call, root, random);
            root.Release();
            if (call.Record != null) log.Publish();
            return decision;
        }

        #endregion

        #region Helpers

        private static ISubjectContext<TSubject> HolderOf(TContext context) =>
            typeof(TContext).IsValueType ? null : context as ISubjectContext<TSubject>;

        private static Frame<TContext, TAction, TSubject> Evaluate(in Call<TContext, TAction, TSubject> call,
            Reasoner<TContext, TAction, TSubject> reasoner, Frame<TContext, TAction, TSubject> parent, OptionChain prefix)
        {
            var frame = Frame<TContext, TAction, TSubject>.Rent();
            frame.Reasoner = reasoner;
            frame.Parent = parent;
            frame.Prefix = prefix;
            frame.Order = reasoner.Order;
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
                JudgeOption(call, frame, gathered, isFallback && !fallbackSeen);
                fallbackSeen |= isFallback;
            }

            Narrowing<TContext, TAction, TSubject>.Apply(call, frame);
            return frame;
        }

        private static void Gather(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame)
        {
            var own = frame.Reasoner.Options;
            for (var i = 0; i < own.Count; i++)
                frame.Gathered.Add(new Gathered<TContext, TAction, TSubject>
                    { Option = own[i], Id = own[i]?.Id ?? string.Empty });

            var sources = frame.Reasoner.Sources;
            for (var i = 0; i < sources.Count; i++)
            {
                var source = sources[i];
                if (source == null)
                {
                    frame.Gathered.Add(new Gathered<TContext, TAction, TSubject> { Id = string.Empty });
                    continue;
                }

                frame.FromSource.Clear();
                source.Collect(call.Context, frame.FromSource);
                for (var j = 0; j < frame.FromSource.Count; j++) Merge(call, frame, source.Id, frame.FromSource[j]);
            }
        }

        private static void Merge(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame,
            string sourceId, Option<TContext, TAction, TSubject> option)
        {
            var id = option == null ? string.Empty : call.Memory.Join(sourceId, SourceSeparator, option.Id);
            if (option != null)
                for (var i = 0; i < frame.Gathered.Count; i++)
                    if (frame.Gathered[i].Option != null && frame.Gathered[i].Id == id)
                        return;

            frame.Gathered.Add(new Gathered<TContext, TAction, TSubject> { Option = option, Id = id });
        }

        private static void JudgeOption(in Call<TContext, TAction, TSubject> call,
            Frame<TContext, TAction, TSubject> frame, in Gathered<TContext, TAction, TSubject> gathered,
            bool isFallback)
        {
            var option = gathered.Option;
            if (option == null)
            {
                var missing = call.Record?.AddCandidate(frame.Depth);
                if (missing != null) missing.Drop = DropReason.MissingEntry;
                return;
            }

            var entry = new Entry<TContext, TAction, TSubject>
            {
                Option = option,
                Chain = call.Memory.Extend(frame.Prefix, gathered.Id),
                First = frame.Pairs.Count
            };

            if (CollectSubjects(call, frame, ref entry)) JudgeSubjects(call, frame, entry, isFallback);
            else JudgePair(call, frame, entry, default, false, isFallback);

            entry.Count = frame.Pairs.Count - entry.First;
            for (var i = entry.First; isFallback && i < frame.Pairs.Count; i++)
                if (frame.Pairs[i].Drop == DropReason.None)
                    frame.Fallback = frame.Entries.Count;
            frame.Entries.Add(entry);
        }

        private static bool CollectSubjects(in Call<TContext, TAction, TSubject> call,
            Frame<TContext, TAction, TSubject> frame, ref Entry<TContext, TAction, TSubject> entry)
        {
            var option = entry.Option;
            var subjects = frame.Collected;
            subjects.Clear();
            if (option.Subjects != null)
            {
                option.Subjects.Collect(call.Context, subjects);
                return true;
            }

            var byAction = frame.Reasoner.ActionSubjects;
            if (byAction == null || option.Action == null || option.ResolveChild() != null) return false;
            if (!byAction.Collect(call.Context, option.Action, subjects)) return false;
            entry.ByAction = byAction;
            return true;
        }

        private static void JudgeSubjects(in Call<TContext, TAction, TSubject> call,
            Frame<TContext, TAction, TSubject> frame, in Entry<TContext, TAction, TSubject> entry, bool isFallback)
        {
            var subjects = frame.Collected;
            var judged = false;
            for (var i = 0; i < subjects.Count; i++)
            {
                var subject = subjects[i];
                if (subject == null || Repeats(subjects, i)) continue;
                judged = true;
                JudgePair(call, frame, entry, subject, true, isFallback);
            }

            if (!judged) RecordUnjudged(call, frame, entry, DropReason.NoSubject);
        }

        private static bool Repeats(List<TSubject> subjects, int index)
        {
            var comparer = EqualityComparer<TSubject>.Default;
            for (var i = 0; i < index; i++)
                if (subjects[i] != null && comparer.Equals(subjects[i], subjects[index]))
                    return true;
            return false;
        }

        private static void RecordUnjudged(in Call<TContext, TAction, TSubject> call,
            Frame<TContext, TAction, TSubject> frame, in Entry<TContext, TAction, TSubject> entry, DropReason drop)
        {
            var record = call.Record?.AddCandidate(frame.Depth);
            if (record == null) return;
            Describe(record, entry, 0);
            record.Tier = entry.Option.Tier;
            record.Factor = 1f;
            record.Drop = drop;
        }

        private static void JudgePair(in Call<TContext, TAction, TSubject> call,
            Frame<TContext, TAction, TSubject> frame, in Entry<TContext, TAction, TSubject> entry, TSubject subject,
            bool hasSubject, bool isFallback)
        {
            var holder = hasSubject ? call.Holder : null;
            var previous = holder != null ? holder.Subject : default;
            if (holder != null) holder.Subject = subject;
            try
            {
                Judge(call, frame, entry, subject, hasSubject, isFallback);
            }
            finally
            {
                if (holder != null) holder.Subject = previous;
            }
        }

        private static void Judge(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame,
            in Entry<TContext, TAction, TSubject> entry, TSubject subject, bool hasSubject, bool isFallback)
        {
            var option = entry.Option;
            var record = call.Record?.AddCandidate(frame.Depth);
            var pair = new Pair<TContext, TAction, TSubject>
            {
                Subject = subject,
                HasSubject = hasSubject,
                Record = record,
                Worth = 1f,
                PoolWorth = 1f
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
                var change = modifier.Modify(call.Context, entry.Chain.Path, option.Action);
                if (change.IsNone) continue;
                finite &= IsFinite(change.WeightMultiplier);
                modifiedWeight *= change.WeightMultiplier;
                tierShift += change.TierShift;
                disabled |= change.Disables;
                pair.Forced |= change.Forces;
                record?.Modifiers.Add(new ModifierRecord(modifier.Label, change));
            }

            pair.Tier = option.Tier + boost + tierShift;

            var drop = DropReason.None;
            var left = 0f;
            var factor = 1d;
            var inertia = 1f;
            if (disabled)
            {
                drop = DropReason.Disabled;
                pair.Forced = false;
            }
            else if (!isFallback && !pair.Forced)
            {
                drop = Bar(call, frame, entry, out left);
            }

            if (drop == DropReason.None && !isFallback)
            {
                factor = Factors(call, frame, entry, record, ref finite);
                if (!pair.Forced) inertia = Inertia(call, frame, entry.Chain);
                finite &= IsFinite(inertia);
            }

            pair.Weight = finite ? Clamp(modifiedWeight * factor * inertia) : 0f;
            if (drop == DropReason.None && !isFallback && !pair.Forced)
            {
                if (!finite) drop = DropReason.NonFiniteWeight;
                else if (pair.Weight <= 0f) drop = DropReason.ZeroWeight;
            }

            if (drop == DropReason.None) drop = Open(call, frame, entry, ref pair);
            if (drop == DropReason.None && hasSubject) Weigh(call, frame, entry, ref pair);

            if (pair.Forced && pair.Weight <= 0f) pair.Weight = 1f;
            pair.Drop = drop;
            pair.Live = drop == DropReason.None && (!isFallback || pair.Forced);
            pair.Held = pair.Live && IsHeld(call, entry, pair);
            if (record != null)
            {
                Describe(record, entry, boost);
                record.Tier = pair.Tier;
                record.FinalWeight = pair.Weight;
                record.Factor = (float)factor;
                record.Inertia = inertia;
                record.Drop = drop;
                record.DropAmount = left;
                if (hasSubject)
                {
                    record.SubjectLabel = SubjectLabels.Of(subject);
                    record.SubjectWorth = pair.Worth;
                }
            }

            frame.Pairs.Add(pair);
        }

        private static void Describe(CandidateRecord record, in Entry<TContext, TAction, TSubject> entry, int boost)
        {
            record.OptionId = entry.Chain.Path;
            record.Label = entry.Option.Label;
            record.IsFallback = entry.Option.IsFallback;
            record.BaseTier = entry.Option.Tier;
            record.TierBoost = boost;
            record.BaseWeight = entry.Option.Weight;
            record.Gate = new AuthoredPart(entry.Option.Gate);
        }

        private static void Weigh(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame,
            in Entry<TContext, TAction, TSubject> entry, ref Pair<TContext, TAction, TSubject> pair)
        {
            var shared = frame.Reasoner.SubjectWeight;
            if (shared != null) pair.PoolWorth = Worth(shared.Weigh(call.Context, pair.Subject));
            var option = entry.Option;
            if (option.SubjectWeight != null) pair.Worth = Worth(option.SubjectWeight.Weigh(call.Context, pair.Subject));
            else if (entry.ByAction != null)
                pair.Worth = Worth(entry.ByAction.Worth(call.Context, option.Action, pair.Subject));
            else pair.Worth = pair.PoolWorth;
        }

        private static DropReason Bar(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame,
            in Entry<TContext, TAction, TSubject> entry, out float left)
        {
            left = 0f;
            var option = entry.Option;
            if (option.Gate != null && !option.Gate.Evaluate(call.Context)) return DropReason.GateFalse;
            return call.Memory.CheckLimits(option.Limits, frame.Prefix, entry.Chain, out left);
        }

        private static double Factors(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame,
            in Entry<TContext, TAction, TSubject> entry, CandidateRecord record, ref bool finite)
        {
            var considerations = entry.Option.Considerations;
            if (considerations.Count == 0) return 1d;

            var history = call.Memory.HistoryOf(entry.Chain.Path);
            var product = 1d;
            for (var i = 0; i < considerations.Count; i++)
            {
                var consideration = considerations[i];
                if (consideration == null)
                {
                    frame.Reasoner.WarnMissingConsideration();
                    record?.Factors.Add(new FactorRecord("Missing consideration", 1f));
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
                record?.Factors.Add(new FactorRecord(consideration.Label, value));
            }

            return product;
        }

        private static float Inertia(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame,
            OptionChain chain)
        {
            if (!call.Memory.IsCurrent(chain)) return 1f;
            return (call.Settings?.Selection ?? frame.Reasoner.Selection).Inertia;
        }

        private static bool IsHeld(in Call<TContext, TAction, TSubject> call, in Entry<TContext, TAction, TSubject> entry,
            in Pair<TContext, TAction, TSubject> pair)
        {
            if (!call.Memory.IsRunning(entry.Chain)) return false;
            if (pair.Child != null && pair.Child.Held >= 0) return true;
            var time = entry.Option.CommitTime;
            return time > 0f && call.Memory.HistoryOf(entry.Chain.Path).SecondsSinceChosen < time;
        }

        private static DropReason Open(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame,
            in Entry<TContext, TAction, TSubject> entry, ref Pair<TContext, TAction, TSubject> pair)
        {
            var child = entry.Option.ResolveChild();
            if (child == null) return entry.Option.Action == null ? DropReason.MissingEntry : DropReason.None;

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

            var opened = Evaluate(call, child, frame, entry.Chain);
            if (opened.CanAct)
            {
                pair.Child = opened;
                return DropReason.None;
            }

            opened.Release();
            return DropReason.EmptyChild;
        }

        private static int Boost(in Call<TContext, TAction, TSubject> call, Option<TContext, TAction, TSubject> option)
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

        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

        private static float Clamp(double weight)
        {
            if (!(weight > 0d)) return 0f;
            return (float)(weight < MaxWeight ? weight : MaxWeight);
        }

        private static float Worth(float value) => IsFinite(value) ? Clamp(value) : 0f;

        #endregion
    }
}
