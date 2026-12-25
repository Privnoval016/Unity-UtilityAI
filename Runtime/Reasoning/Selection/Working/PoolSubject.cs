namespace UtilityAI
{
    /** <summary>A distinct subject of a reasoner's candidates, with its worth and chance.</summary> */
    internal struct PoolSubject<TSubject>
    {
        public TSubject Subject;
        public float Worth;
        public float Odds;
    }
}
