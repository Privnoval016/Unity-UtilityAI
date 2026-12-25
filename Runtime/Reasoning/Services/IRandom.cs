namespace UtilityAI
{
    /** <summary>The source of a decision's rolls.</summary> */
    public interface IRandom
    {
        /** <summary>The next roll, from 0 to 1.</summary> */
        float Roll();
    }
}
