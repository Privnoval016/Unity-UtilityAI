using System;

namespace UtilityAI
{
    /** <summary>A reasoner whose actions act on nothing.</summary> */
    [Serializable]
    public class Reasoner<TContext, TAction> : Reasoner<TContext, TAction, NoSubject> where TAction : class { }
}
