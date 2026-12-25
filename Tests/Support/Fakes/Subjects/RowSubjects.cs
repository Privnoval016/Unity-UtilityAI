using System;
using System.Collections.Generic;
using UnityEngine;

namespace UtilityAI.Tests
{
    /** <summary>Subjects by action: every action but one takes them, each worth its factor.</summary> */
    [Serializable]
    public sealed class RowSubjects : IActionSubjects<ProbeContext, ProbeAction, ProbeSubject>
    {
        #region Inspector Fields

        [SerializeField, Tooltip("The action that takes no subject.")]
        private string alone;

        [SerializeField, Tooltip("The subjects offered to the others.")]
        private List<ProbeSubject> subjects = new();

        #endregion

        #region Properties

        /** <summary>The names of the actions asked about.</summary> */
        public HashSet<string> Asked { get; } = new();

        #endregion

        #region Public API

        /** <summary>An empty one, for serialization.</summary> */
        public RowSubjects() { }

        /** <summary>Offers these to every action not of the lone name.</summary> */
        public RowSubjects(string alone, params ProbeSubject[] offered)
        {
            this.alone = alone;
            subjects.AddRange(offered);
        }

        /** <summary>Adds the subjects, or says the action takes none.</summary> */
        public bool Collect(ProbeContext context, ProbeAction action, List<ProbeSubject> into)
        {
            Asked.Add(action.Name);
            if (action.Name == alone) return false;
            for (var i = 0; i < subjects.Count; i++) into.Add(subjects[i]);
            return true;
        }

        /** <summary>The subject's factor.</summary> */
        public float Worth(ProbeContext context, ProbeAction action, ProbeSubject subject) => subject.Factor;

        #endregion
    }
}
