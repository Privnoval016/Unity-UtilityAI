using System.Collections.Generic;

namespace UtilityAI.Samples
{
    /** <summary>What a duelist sees; the rival being judged is set while its options are.</summary> */
    public sealed class DuelContext : ISubjectContext<Rival>
    {
        #region Properties

        /** <summary>Everyone opposite, in a fixed order.</summary> */
        public List<Rival> Rivals { get; } = new();

        /** <summary>The rival being judged.</summary> */
        public Rival Subject { get; set; }

        #endregion
    }
}
