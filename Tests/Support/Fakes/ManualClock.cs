namespace UtilityAI.Tests
{
    /** <summary>A clock the test sets.</summary> */
    public sealed class ManualClock : IClock
    {
        #region Properties

        /** <summary>The time.</summary> */
        public double Now { get; set; }

        #endregion
    }
}
