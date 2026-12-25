namespace UtilityAI
{
    /** <summary>Optional on a curve: it can be left with nothing drawn.</summary> */
    public interface IAuthoredCurve
    {
        /** <summary>Whether nothing is drawn, so it reads as 1.</summary> */
        bool IsBlank { get; }
    }
}
