using UnityEngine;

namespace UtilityAI
{
    /** <summary>Optional on a consideration: it places a reading in a range and shapes it by a curve.</summary> */
    public interface IRangedConsideration
    {
        /** <summary>The written label; empty when none was.</summary> */
        string AuthoredLabel { get; }

        /** <summary>The low end of the range.</summary> */
        float Min { get; }

        /** <summary>The high end of the range.</summary> */
        float Max { get; }

        /** <summary>The shape; null for linear.</summary> */
        IResponseCurve Curve { get; }

        /** <summary>The reading.</summary> */
        AuthoredPart AuthoredReading { get; }

        /** <summary>The reading's unit; empty without one.</summary> */
        string Unit { get; }

        /** <summary>The reading's usual span; 0 to 1 without one.</summary> */
        Vector2 ReadingRange { get; }
    }
}
