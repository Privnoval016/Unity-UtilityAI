namespace UtilityAI
{
    /** <summary>Turns a position in a range, 0 to 1, into a factor, 0 to 1.</summary> */
    public interface IResponseCurve
    {
        /** <summary>The factor at a position.</summary> */
        float Evaluate(float position);
    }
}
