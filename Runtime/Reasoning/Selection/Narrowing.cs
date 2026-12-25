using System.Collections.Generic;

namespace UtilityAI
{
    /**
     * <summary>From judged candidates to each one's odds: the winning tier or the held or forced candidates, the masses
     * under the reasoner's order, and the cuts. Draws nothing.</summary>
     */
    internal static class Narrowing<TContext, TAction, TSubject> where TAction : class
    {
        #region Public API

        public static void Apply(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame)
        {
            Admit(call, frame);
            if (!frame.AnyLive) FallBack(frame);
            else if (frame.Order == ChoiceOrder.SubjectFirst) BySubject(call, frame);
            else ByOption(call, frame);
            Write(frame);
        }

        /** <summary>Sets each option's mass for one subject under Subject First, or for none.</summary> */
        public static float Reach(Frame<TContext, TAction, TSubject> frame, TSubject subject, bool hasSubject)
        {
            var pairs = frame.Pairs;
            var comparer = EqualityComparer<TSubject>.Default;
            for (var e = 0; e < frame.Entries.Count; e++)
            {
                var entry = frame.Entries[e];
                entry.Mass = 0f;
                entry.Reaching = -1;
                for (var i = entry.First; i < entry.First + entry.Count; i++)
                {
                    var pair = pairs[i];
                    if (!pair.In) continue;
                    if (pair.HasSubject && !(hasSubject && comparer.Equals(pair.Subject, subject))) continue;
                    entry.Mass = pair.Weight;
                    entry.Reaching = i;
                }

                frame.Entries[e] = entry;
            }

            return Cut(frame);
        }

        #endregion

        #region Helpers

        private static void Admit(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame)
        {
            var pairs = frame.Pairs;
            var forced = false;
            var top = int.MinValue;
            frame.AnyLive = false;
            for (var i = 0; i < pairs.Count; i++)
            {
                if (!pairs[i].Live) continue;
                frame.AnyLive = true;
                forced |= pairs[i].Forced;
                if (pairs[i].Tier > top) top = pairs[i].Tier;
            }

            frame.Held = -1;
            for (var e = 0; !forced && frame.Held < 0 && e < frame.Entries.Count; e++)
            {
                var entry = frame.Entries[e];
                for (var i = entry.First; i < entry.First + entry.Count; i++)
                    if (pairs[i].Held && pairs[i].Tier == top)
                        frame.Held = e;
            }

            for (var e = 0; e < frame.Entries.Count; e++)
            {
                var entry = frame.Entries[e];
                for (var i = entry.First; i < entry.First + entry.Count; i++)
                {
                    var pair = pairs[i];
                    pair.In = pair.Live && (forced ? pair.Forced
                        : pair.Tier == top && (frame.Held < 0 || frame.Held == e));
                    pairs[i] = pair;
                }
            }

            frame.Cut = forced || frame.Held >= 0 ? null : call.Settings?.Selection ?? frame.Reasoner.Selection;
        }

        private static void FallBack(Frame<TContext, TAction, TSubject> frame)
        {
            if (frame.Fallback < 0) return;
            var entry = frame.Entries[frame.Fallback];
            for (var i = entry.First; i < entry.First + entry.Count; i++)
            {
                var pair = frame.Pairs[i];
                pair.In = pair.Drop == DropReason.None;
                pair.Weight = 1f;
                frame.Pairs[i] = pair;
            }

            WeighByWorth(frame, entry);
            Share(frame, entry, 1f);
        }

        private static void ByOption(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame)
        {
            for (var e = 0; e < frame.Entries.Count; e++)
            {
                var entry = frame.Entries[e];
                entry.Mass = WeighByWorth(frame, entry);
                frame.Entries[e] = entry;
            }

            var total = Cut(frame);
            for (var e = 0; e < frame.Entries.Count; e++)
            {
                var entry = frame.Entries[e];
                if (entry.Mass > 0f) Share(frame, entry, entry.Mass / total);
            }

            if (frame.Order != ChoiceOrder.Together || call.Record == null) return;
            CollectSubjects(frame);
            for (var s = 0; s < frame.Subjects.Count; s++)
            {
                var subject = frame.Subjects[s];
                subject.Odds = OddsOf(frame, subject.Subject);
                frame.Subjects[s] = subject;
            }

            Table(call, frame);
        }

        private static float WeighByWorth(Frame<TContext, TAction, TSubject> frame,
            in Entry<TContext, TAction, TSubject> entry)
        {
            var pairs = frame.Pairs;
            var anyWorth = false;
            for (var i = entry.First; i < entry.First + entry.Count; i++)
                anyWorth |= pairs[i].In && pairs[i].Worth > 0f;

            var mass = 0f;
            for (var i = entry.First; i < entry.First + entry.Count; i++)
            {
                var pair = pairs[i];
                if (!pair.In) continue;
                pair.In = !anyWorth || pair.Worth > 0f;
                if (pair.In && pair.Weight > mass) mass = pair.Weight;
                pairs[i] = pair;
            }

            return mass;
        }

        private static void Share(Frame<TContext, TAction, TSubject> frame, in Entry<TContext, TAction, TSubject> entry,
            float odds)
        {
            var pairs = frame.Pairs;
            var proportional = frame.Order == ChoiceOrder.Together || entry.Option.SubjectStep == SubjectStep.Proportional;
            var best = 0d;
            var sum = 0d;
            var ties = 0;
            var count = 0;
            for (var i = entry.First; i < entry.First + entry.Count; i++)
            {
                if (!pairs[i].In) continue;
                var score = (double)pairs[i].Worth * pairs[i].Weight;
                sum += score;
                count++;
                if (score > best)
                {
                    best = score;
                    ties = 1;
                }
                else if (score == best) ties++;
            }

            for (var i = entry.First; i < entry.First + entry.Count; i++)
            {
                var pair = pairs[i];
                if (!pair.In) continue;
                var score = (double)pair.Worth * pair.Weight;
                if (proportional) pair.Share = sum > 0d ? (float)(score / sum) : 1f / count;
                else pair.Share = score == best ? 1f / ties : 0f;
                pair.Odds = odds * pair.Share;
                pairs[i] = pair;
            }
        }

        private static void BySubject(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame)
        {
            CollectSubjects(frame);
            var total = 0f;
            for (var s = 0; s < frame.Subjects.Count; s++) total += frame.Subjects[s].Worth;

            for (var s = 0; s < frame.Subjects.Count; s++)
            {
                var subject = frame.Subjects[s];
                subject.Odds = total > 0f ? subject.Worth / total : 1f / frame.Subjects.Count;
                frame.Subjects[s] = subject;
                if (subject.Odds > 0f) Spread(frame, subject.Subject, true, subject.Odds);
            }

            if (frame.Subjects.Count == 0) Spread(frame, default, false, 1f);
            if (call.Record != null) Table(call, frame);
        }

        private static void Spread(Frame<TContext, TAction, TSubject> frame, TSubject subject, bool hasSubject,
            float odds)
        {
            var total = Reach(frame, subject, hasSubject);
            for (var e = 0; e < frame.Entries.Count; e++)
            {
                var entry = frame.Entries[e];
                if (!(entry.Mass > 0f)) continue;
                var pair = frame.Pairs[entry.Reaching];
                pair.Odds += odds * entry.Mass / total;
                frame.Pairs[entry.Reaching] = pair;
            }
        }

        private static void CollectSubjects(Frame<TContext, TAction, TSubject> frame)
        {
            var comparer = EqualityComparer<TSubject>.Default;
            for (var i = 0; i < frame.Pairs.Count; i++)
            {
                var pair = frame.Pairs[i];
                if (!pair.In || !pair.HasSubject) continue;
                var known = false;
                for (var s = 0; !known && s < frame.Subjects.Count; s++)
                    known = comparer.Equals(frame.Subjects[s].Subject, pair.Subject);
                if (!known)
                    frame.Subjects.Add(new PoolSubject<TSubject> { Subject = pair.Subject, Worth = pair.PoolWorth });
            }
        }

        private static float OddsOf(Frame<TContext, TAction, TSubject> frame, TSubject subject)
        {
            var comparer = EqualityComparer<TSubject>.Default;
            var sum = 0f;
            for (var i = 0; i < frame.Pairs.Count; i++)
                if (frame.Pairs[i].HasSubject && comparer.Equals(frame.Pairs[i].Subject, subject))
                    sum += frame.Pairs[i].Odds;
            return sum;
        }

        private static void Table(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame)
        {
            for (var s = 0; s < frame.Subjects.Count; s++)
            {
                var subject = frame.Subjects[s];
                call.Record.Subjects.Add(new SubjectRecord(frame.Depth, SubjectLabels.Of(subject.Subject),
                    subject.Worth, subject.Odds));
            }
        }

        private static float Cut(Frame<TContext, TAction, TSubject> frame)
        {
            var entries = frame.Entries;
            var masses = frame.Weights;
            masses.Clear();
            var best = 0f;
            for (var e = 0; e < entries.Count; e++)
            {
                masses.Add(entries[e].Mass);
                if (entries[e].Mass > best) best = entries[e].Mass;
            }

            var selection = frame.Cut;
            var total = 0f;
            for (var e = 0; e < entries.Count; e++)
            {
                var entry = entries[e];
                if (selection != null && !Keeps(selection, masses, entry.Mass, best))
                {
                    entry.Mass = 0f;
                    entries[e] = entry;
                }

                total += entry.Mass;
            }

            return total;
        }

        private static bool Keeps(SelectionSettings selection, List<float> masses, float mass, float best)
        {
            if (selection.WithinTier == WithinTier.BestShare)
                return mass >= (selection.BestShare > 1f ? 1f : selection.BestShare) * best;
            if (selection.WithinTier != WithinTier.TopN || selection.TopN <= 0) return true;

            var heavier = 0;
            for (var i = 0; i < masses.Count; i++)
                if (masses[i] > mass)
                    heavier++;
            return heavier < selection.TopN;
        }

        private static void Write(Frame<TContext, TAction, TSubject> frame)
        {
            for (var e = 0; e < frame.Entries.Count; e++)
            {
                var entry = frame.Entries[e];
                for (var i = entry.First; i < entry.First + entry.Count; i++)
                {
                    var pair = frame.Pairs[i];
                    if (pair.Record == null) continue;
                    pair.Record.Odds = pair.Odds;
                    pair.Record.Held = frame.Held == e && pair.In;
                }
            }
        }

        #endregion
    }
}
