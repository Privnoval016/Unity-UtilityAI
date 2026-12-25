using System.Collections.Generic;

namespace UtilityAI.EditorTools
{
    /** <summary>The option ids a reasoner's limits can name: its own, then nested ones by path.</summary> */
    public static class IdChoices
    {
        private const int MaxDepth = 8;

        #region Public API

        /** <summary>Every nameable id, in option order.</summary> */
        public static List<IdChoice> For(IAuthoredReasoner reasoner)
        {
            var choices = new List<IdChoice>();
            Add(reasoner, string.Empty, string.Empty, 1, choices);
            return choices;
        }

        #endregion

        #region Helpers

        private static void Add(IAuthoredReasoner reasoner, string idPath, string labelPath, int depth,
            List<IdChoice> choices)
        {
            if (reasoner == null || depth > MaxDepth) return;
            var options = reasoner.AuthoredOptions;
            for (var i = 0; i < options.Count; i++)
            {
                var option = options[i];
                if (option == null || string.IsNullOrEmpty(option.Id)) continue;
                var id = idPath + option.Id;
                var label = labelPath + option.Label;
                choices.Add(new IdChoice(id, label));
                Add(option.AuthoredChildAsset ?? option.AuthoredChild, id + "/", label + "/", depth + 1, choices);
            }
        }

        #endregion
    }
}
