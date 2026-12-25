using System;

namespace UtilityAI
{
    /** <summary>The subject type of reasoners whose actions act on nothing.</summary> */
    public readonly struct NoSubject : IEquatable<NoSubject>
    {
        #region Public API

        /** <summary>All values are equal.</summary> */
        public bool Equals(NoSubject other) => true;

        /** <summary>True for any <see cref="NoSubject"/>.</summary> */
        public override bool Equals(object obj) => obj is NoSubject;

        /** <summary>A constant.</summary> */
        public override int GetHashCode() => 0;

        #endregion
    }
}
