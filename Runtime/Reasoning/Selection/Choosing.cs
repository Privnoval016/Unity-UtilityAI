namespace UtilityAI
{
    /**
     * <summary>The rolls, from the top reasoner down: under Subject First the subject then the option, otherwise the
     * option then its subject, then the nested choice. A draw is made only between two or more.</summary>
     */
    internal static class Choosing<TContext, TAction, TSubject> where TAction : class
    {
        #region Public API

        public static Decision<TAction, TSubject> Choose(in Call<TContext, TAction, TSubject> call,
            Frame<TContext, TAction, TSubject> frame, IRandom random)
        {
            var kind = DecisionKind.Chosen;
            TSubject subject = default;
            var hasSubject = false;
            while (true)
            {
                int index;
                if (!frame.AnyLive)
                {
                    if (frame.Fallback < 0)
                        return Answer(call, DecisionKind.Nothing, null, default, false, OptionChain.Empty, null);
                    kind = DecisionKind.Fallback;
                    index = PickSubject(call, frame, frame.Entries[frame.Fallback], random);
                }
                else if (frame.Order == ChoiceOrder.SubjectFirst)
                {
                    index = SubjectThenOption(call, frame, random);
                }
                else
                {
                    var entry = frame.Entries[PickOption(call, frame, random)];
                    index = PickSubject(call, frame, entry, random);
                }

                var pair = frame.Pairs[index];
                if (pair.HasSubject)
                {
                    subject = pair.Subject;
                    hasSubject = true;
                }

                if (pair.Child == null)
                {
                    var won = EntryOf(frame, index);
                    return Answer(call, kind, won.Option.Action, subject, hasSubject, won.Chain, won.Option.Label);
                }

                frame = pair.Child;
            }
        }

        #endregion

        #region Helpers

        private static Entry<TContext, TAction, TSubject> EntryOf(Frame<TContext, TAction, TSubject> frame, int pair)
        {
            var e = 0;
            while (pair >= frame.Entries[e].First + frame.Entries[e].Count) e++;
            return frame.Entries[e];
        }

        private static int SubjectThenOption(in Call<TContext, TAction, TSubject> call,
            Frame<TContext, TAction, TSubject> frame, IRandom random)
        {
            TSubject subject = default;
            var hasSubject = frame.Subjects.Count > 0;
            if (hasSubject)
            {
                frame.Weights.Clear();
                for (var s = 0; s < frame.Subjects.Count; s++) frame.Weights.Add(frame.Subjects[s].Odds);
                subject = frame.Subjects[Pick(call, frame, DrawPurpose.Subject, random)].Subject;
                Step(call, frame, DrawPurpose.Subject, call.Record != null ? SubjectLabels.Of(subject) : null);
            }

            Narrowing<TContext, TAction, TSubject>.Reach(frame, subject, hasSubject);
            return frame.Entries[PickOption(call, frame, random)].Reaching;
        }

        private static int PickOption(in Call<TContext, TAction, TSubject> call,
            Frame<TContext, TAction, TSubject> frame, IRandom random)
        {
            frame.Weights.Clear();
            for (var e = 0; e < frame.Entries.Count; e++) frame.Weights.Add(frame.Entries[e].Mass);
            var index = Pick(call, frame, DrawPurpose.Option, random);
            Step(call, frame, DrawPurpose.Option, frame.Entries[index].Option.Label);
            return index;
        }

        private static int PickSubject(in Call<TContext, TAction, TSubject> call,
            Frame<TContext, TAction, TSubject> frame, in Entry<TContext, TAction, TSubject> entry, IRandom random)
        {
            frame.Weights.Clear();
            for (var i = entry.First; i < entry.First + entry.Count; i++)
                frame.Weights.Add(frame.Pairs[i].In ? frame.Pairs[i].Share : 0f);
            var index = entry.First + Pick(call, frame, DrawPurpose.Subject, random);
            var pair = frame.Pairs[index];
            if (pair.HasSubject)
                Step(call, frame, DrawPurpose.Subject, call.Record != null ? SubjectLabels.Of(pair.Subject) : null);
            return index;
        }

        private static int Pick(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame,
            DrawPurpose purpose, IRandom random)
        {
            var weights = frame.Weights;
            var total = 0f;
            var rolling = 0;
            for (var i = 0; i < weights.Count; i++)
            {
                if (!(weights[i] > 0f)) continue;
                rolling++;
                total += weights[i];
            }

            var target = 0f;
            if (rolling > 1)
            {
                var roll = random.Roll();
                call.Record?.Draws.Add(new DrawRecord(purpose, frame.Depth, roll));
                if (!(roll > 0f)) roll = 0f;
                if (roll > 1f) roll = 1f;
                target = roll * total;
            }

            var sum = 0f;
            var last = -1;
            for (var i = 0; i < weights.Count; i++)
            {
                if (!(weights[i] > 0f)) continue;
                last = i;
                sum += weights[i];
                if (target < sum) break;
            }

            return last;
        }

        private static void Step(in Call<TContext, TAction, TSubject> call, Frame<TContext, TAction, TSubject> frame,
            DrawPurpose purpose, string picked) =>
            call.Record?.Steps.Add(new StepRecord(frame.Depth, frame.Order, purpose, picked));

        private static Decision<TAction, TSubject> Answer(in Call<TContext, TAction, TSubject> call, DecisionKind kind,
            TAction action, TSubject subject, bool hasSubject, OptionChain chain, string label)
        {
            if (call.Record != null)
            {
                call.Record.Kind = kind;
                call.Record.ChosenId = chain.Count > 0 ? chain.Path : null;
                call.Record.ChosenLabel = label;
                call.Record.ChosenSubjectLabel = hasSubject ? SubjectLabels.Of(subject) : null;
            }

            return new Decision<TAction, TSubject>(kind, action, subject, hasSubject, chain, call.Record);
        }

        #endregion
    }
}
