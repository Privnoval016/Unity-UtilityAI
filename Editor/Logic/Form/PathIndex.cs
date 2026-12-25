using System.Globalization;

namespace UtilityAI.EditorTools
{
    /** <summary>The list index a property path ends on.</summary> */
    public static class PathIndex
    {
        #region Public API

        /** <summary>The number in the path's last brackets, or -1.</summary> */
        public static int Of(string path)
        {
            if (string.IsNullOrEmpty(path) || path[path.Length - 1] != ']') return -1;
            var open = path.LastIndexOf('[');
            return open >= 0 && int.TryParse(path.Substring(open + 1, path.Length - open - 2), NumberStyles.None,
                CultureInfo.InvariantCulture, out var index)
                ? index
                : -1;
        }

        #endregion
    }
}
