using System.Collections.Generic;

namespace UtilityAI
{
    /** <summary>One logged choice and its reasons. Pooled: valid until its log's ring wraps; copy to keep.</summary> */
    public sealed class DecisionRecord
    {
        #region Private Fields

        private readonly List<CandidateRecord> _candidates = new();
        private readonly Stack<CandidateRecord> _spare = new();

        #endregion

        #region Properties

        /** <summary>How the choice came about.</summary> */
        public DecisionKind Kind { get; internal set; }

        /** <summary>The number of the choice in its log, rising.</summary> */
        public int Number { get; internal set; }

        /** <summary>The winner's full id; null for nothing and external choices.</summary> */
        public string ChosenId { get; internal set; }

        /** <summary>The winner's name; null for nothing.</summary> */
        public string ChosenLabel { get; internal set; }

        /** <summary>The chosen subject's name; null for none.</summary> */
        public string ChosenSubjectLabel { get; internal set; }

        /** <summary>Why an external choice was made; null otherwise.</summary> */
        public string Reason { get; internal set; }

        /** <summary>Every option judged, nested ones after their parent.</summary> */
        public IReadOnlyList<CandidateRecord> Candidates => _candidates;

        /** <summary>The choices made, in order.</summary> */
        public List<StepRecord> Steps { get; } = new();

        /** <summary>The subject tables of reasoners choosing by Subject First or Together.</summary> */
        public List<SubjectRecord> Subjects { get; } = new();

        /** <summary>Every roll, in draw order.</summary> */
        public List<DrawRecord> Draws { get; } = new();

        #endregion

        #region Public API

        /** <summary>An independent copy that the ring never overwrites.</summary> */
        public DecisionRecord Copy()
        {
            var copy = new DecisionRecord
            {
                Kind = Kind,
                Number = Number,
                ChosenId = ChosenId,
                ChosenLabel = ChosenLabel,
                ChosenSubjectLabel = ChosenSubjectLabel,
                Reason = Reason
            };
            for (var i = 0; i < _candidates.Count; i++) copy._candidates.Add(_candidates[i].Copy());
            copy.Draws.AddRange(Draws);
            copy.Steps.AddRange(Steps);
            copy.Subjects.AddRange(Subjects);
            return copy;
        }

        #endregion

        #region Helpers

        internal CandidateRecord AddCandidate(int depth)
        {
            var candidate = _spare.Count > 0 ? _spare.Pop() : new CandidateRecord();
            candidate.Clear();
            candidate.Depth = depth;
            _candidates.Add(candidate);
            return candidate;
        }

        internal void Clear()
        {
            for (var i = _candidates.Count - 1; i >= 0; i--) _spare.Push(_candidates[i]);
            _candidates.Clear();
            Draws.Clear();
            Steps.Clear();
            Subjects.Clear();
            Kind = DecisionKind.Nothing;
            Number = 0;
            ChosenId = null;
            ChosenLabel = null;
            ChosenSubjectLabel = null;
            Reason = null;
        }

        #endregion
    }
}
