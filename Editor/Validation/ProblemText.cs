using System.Globalization;

namespace UtilityAI.EditorTools
{
    /** <summary>The heading over a reasoner's findings.</summary> */
    public static class ProblemText
    {
        #region Public API

        /** <summary>How many there are.</summary> */
        public static string Summary(int count) =>
            count.ToString(CultureInfo.InvariantCulture) + (count == 1 ? " problem" : " problems");

        #endregion
    }
}
