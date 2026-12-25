using System.Globalization;
using Extensions.EditorTools;

namespace UtilityAI.EditorTools
{
    /** <summary>The words an option is folded to.</summary> */
    public static class OptionText
    {
        private const string Gap = "   ";

        #region Public API

        /** <summary>Label, the action's summary, tier, weight and the gate's summary on one line.</summary> */
        public static string Headline(IAuthoredOption option)
        {
            if (option == null) return "Empty option";

            var line = string.IsNullOrEmpty(option.Label) ? "Unnamed option" : option.Label;
            var summary = option.AuthoredChild != null || option.AuthoredChildAsset != null
                ? "Nested"
                : option.AuthoredAction.Capability<IOptionSummary>()?.Summary;
            if (!string.IsNullOrEmpty(summary)) line += ": " + summary;
            line += Gap + "Tier " + option.Tier.ToString(CultureInfo.InvariantCulture);
            line += Gap + "Weight " + option.Weight.ToString("0.##", CultureInfo.InvariantCulture);
            if (option.IsFallback) line += Gap + "Fallback";
            var gate = Summary(option.AuthoredGate);
            if (gate.Length > 0) line += Gap + "When " + gate;
            return line;
        }

        /** <summary>A part's own summary, else its type's name; empty for none.</summary> */
        public static string Summary(AuthoredPart part)
        {
            if (!part.IsSet) return string.Empty;
            return part.Capability<IOptionSummary>()?.Summary ?? SubclassTypes.Label(part.Type);
        }

        #endregion
    }
}
