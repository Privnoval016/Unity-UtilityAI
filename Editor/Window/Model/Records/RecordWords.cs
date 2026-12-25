using System.Globalization;

namespace UtilityAI.EditorTools
{
    /** <summary>Numbers and names as the window writes them.</summary> */
    public static class RecordWords
    {
        #region Public API

        /** <summary>A weight, factor or worth.</summary> */
        public static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);

        /** <summary>A chance as a percentage; a small one is never written as none.</summary> */
        public static string Percent(float odds)
        {
            if (!(odds > 0f)) return "0%";
            if (odds < 0.01f) return "<1%";
            return (odds * 100f).ToString("0", CultureInfo.InvariantCulture) + "%";
        }

        /** <summary>A tier shift with its sign.</summary> */
        public static string Signed(int value) => value.ToString("+0;-0;0", CultureInfo.InvariantCulture);

        /** <summary>A candidate's option and, after an arrow, its subject.</summary> */
        public static string Name(string label, string subject)
        {
            var name = string.IsNullOrEmpty(label) ? "(missing)" : label;
            return string.IsNullOrEmpty(subject) ? name : name + " → " + subject;
        }

        #endregion
    }
}
