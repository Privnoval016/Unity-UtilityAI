using System;

namespace UtilityAI
{
    /** <summary>The position itself.</summary> */
    [Serializable]
    public sealed class LinearCurve : FormulaCurve
    {
        #region Helpers

        protected override float Shape(float position) => position;

        #endregion
    }
}
