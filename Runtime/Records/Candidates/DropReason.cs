namespace UtilityAI
{
    /** <summary>Why a candidate could not be chosen.</summary> */
    public enum DropReason
    {
        None,
        Disabled,
        GateFalse,
        PerLifetime,
        Cooldown,
        CooldownSeconds,
        MostInARow,
        OnlyAfter,
        NeverAfter,
        ZeroWeight,
        NonFiniteWeight,
        NoSubject,
        MissingEntry,
        EmptyChild,
        SelfReference,
        TooDeep
    }
}
