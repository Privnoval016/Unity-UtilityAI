using System;

namespace UtilityAI.Samples
{
    /** <summary>A rival is worth its threat.</summary> */
    [Serializable]
    public sealed class ThreatWorth : ISubjectWeight<DuelContext, Rival>
    {
        #region Public API

        /** <summary>The threat.</summary> */
        public float Weigh(DuelContext context, Rival subject) => subject.Threat;

        #endregion
    }
}
