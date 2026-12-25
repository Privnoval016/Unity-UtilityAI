using System;

namespace UtilityAI.EditorTools
{
    /** <summary>Trims text to a width, marking the cut with an ellipsis.</summary> */
    public static class TextFit
    {
        private const string Ellipsis = "…";

        #region Public API

        /** <summary>The text, or its longest start that fits with an ellipsis after it.</summary> */
        public static string Trim(string text, float width, Func<string, float> measure)
        {
            if (string.IsNullOrEmpty(text) || measure(text) <= width) return text;
            var low = 0;
            var high = text.Length - 1;
            while (low < high)
            {
                var middle = (low + high + 1) / 2;
                if (measure(text.Substring(0, middle) + Ellipsis) <= width) low = middle;
                else high = middle - 1;
            }

            return text.Substring(0, low).TrimEnd() + Ellipsis;
        }

        #endregion
    }
}
