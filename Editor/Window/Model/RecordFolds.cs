using System.Collections.Generic;

namespace UtilityAI.EditorTools
{
    /** <summary>Which records and rows are open: as the user left them, else by their default.</summary> */
    public sealed class RecordFolds
    {
        /** <summary>Keyed by a record and a row's index, -1 the record itself, resolving to whether it is open.</summary> */
        private readonly Dictionary<(DecisionRecord, int), bool> _folds = new();

        #region Public API

        /** <summary>Whether a record or row is open.</summary> */
        public bool IsOpen(DecisionRecord record, int row, bool byDefault) =>
            _folds.TryGetValue((record, row), out var open) ? open : byDefault;

        /** <summary>Keeps the user's choice.</summary> */
        public void Set(DecisionRecord record, int row, bool open) => _folds[(record, row)] = open;

        #endregion
    }
}
