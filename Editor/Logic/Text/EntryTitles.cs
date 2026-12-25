using System.Globalization;
using Extensions.EditorTools;

namespace UtilityAI.EditorTools
{
    /** <summary>The heading of a list entry.</summary> */
    public static class EntryTitles
    {
        private const string Empty = "Empty";

        #region Public API

        /** <summary>A part's summary or type name.</summary> */
        public static string Part(AuthoredPart part) => part.IsSet ? OptionText.Summary(part) : Empty;

        /** <summary>A consideration's written label, else its type name.</summary> */
        public static string Consideration(AuthoredPart part)
        {
            if (!part.IsSet) return Empty;
            var label = part.Capability<IRangedConsideration>()?.AuthoredLabel
                        ?? part.Capability<IConditionalConsideration>()?.AuthoredLabel;
            return string.IsNullOrEmpty(label) ? SubclassTypes.Label(part.Type) : label;
        }

        /** <summary>A boost's condition and what it adds.</summary> */
        public static string Boost(AuthoredPart condition, int amount) =>
            (condition.IsSet ? OptionText.Summary(condition) : "No condition") + ": tier "
            + amount.ToString("+0;-0;0", CultureInfo.InvariantCulture);

        #endregion
    }
}
