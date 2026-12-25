using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>Label widths that put every value of one draw in the same column.</summary> */
    public static class LabelColumn
    {
        private const float LeastLabel = 60f;
        private const float LeastValue = 100f;

        #region Public API

        /** <summary>Where values start in an area.</summary> */
        public static float At(float x, float width) => x + Mathf.Clamp(width * 0.4f, 110f, 230f);

        /** <summary>A row's label width: up to the column, but leaving the value room on a narrow row.</summary> */
        public static float LabelWidth(float column, float rowX, float rowWidth) =>
            Mathf.Max(40f, Mathf.Min(Mathf.Max(LeastLabel, column - rowX), rowWidth - LeastValue));

        #endregion
    }
}
