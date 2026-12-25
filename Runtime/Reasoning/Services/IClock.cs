namespace UtilityAI
{
    /** <summary>The time cooldowns in seconds are measured on. Time going backwards counts as none passed.</summary> */
    public interface IClock
    {
        /** <summary>Seconds since an arbitrary start.</summary> */
        double Now { get; }
    }
}
