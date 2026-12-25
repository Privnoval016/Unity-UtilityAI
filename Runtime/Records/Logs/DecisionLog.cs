using System;

namespace UtilityAI
{
    /** <summary>An agent's last choices, newest first, in a fixed ring of reused records.</summary> */
    public sealed class DecisionLog
    {
        /** <summary>How many choices are kept.</summary> */
        public const int Capacity = 16;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private const bool RecordsByDefault = true;
#else
        private const bool RecordsByDefault = false;
#endif

        #region Private Fields

        private readonly DecisionRecord[] _ring = new DecisionRecord[Capacity];
        private int _next;

        #endregion

        #region Properties

        /** <summary>Whether choices are recorded. On by default in the Editor and development builds.</summary> */
        public bool Recording { get; set; } = RecordsByDefault;

        /** <summary>How many records are held.</summary> */
        public int Count { get; private set; }

        /** <summary>Rises with every record.</summary> */
        public int Version { get; private set; }

        /** <summary>A record by age, 0 the newest.</summary> */
        public DecisionRecord this[int age]
        {
            get
            {
                if (age < 0 || age >= Count) throw new ArgumentOutOfRangeException(nameof(age));
                return _ring[(_next - 1 - age + Capacity) % Capacity];
            }
        }

        /** <summary>Raised after a record is added.</summary> */
        public event Action OnRecorded = delegate { };

        #endregion

        #region Public API

        /** <summary>Logs a choice the agent made outside a reasoner; ignored while not recording.</summary> */
        public void RecordExternal(string label, string reason)
        {
            if (!Recording) return;
            var record = Open();
            record.Kind = DecisionKind.External;
            record.ChosenLabel = label;
            record.Reason = reason;
            Publish();
        }

        #endregion

        #region Helpers

        internal DecisionRecord Open()
        {
            var record = _ring[_next] ??= new DecisionRecord();
            record.Clear();
            record.Number = Version + 1;
            return record;
        }

        internal void Publish()
        {
            _next = (_next + 1) % Capacity;
            if (Count < Capacity) Count++;
            Version++;
            OnRecorded();
        }

        #endregion
    }
}
