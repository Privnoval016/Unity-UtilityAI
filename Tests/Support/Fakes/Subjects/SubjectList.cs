using System;
using System.Collections.Generic;
using UnityEngine;

namespace UtilityAI.Tests
{
    /** <summary>A source of a fixed list of subjects.</summary> */
    [Serializable]
    public sealed class SubjectList : ISubjectSource<ProbeContext, ProbeSubject>
    {
        #region Inspector Fields

        [SerializeField, Tooltip("The subjects offered.")]
        private List<ProbeSubject> subjects = new();

        #endregion

        #region Public API

        /** <summary>An empty source, for serialization.</summary> */
        public SubjectList() { }

        /** <summary>A source of these.</summary> */
        public SubjectList(params ProbeSubject[] offered) => subjects.AddRange(offered);

        /** <summary>Adds the subjects.</summary> */
        public void Collect(ProbeContext context, List<ProbeSubject> into)
        {
            for (var i = 0; i < subjects.Count; i++) into.Add(subjects[i]);
        }

        #endregion
    }
}
