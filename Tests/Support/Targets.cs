using System.Linq;
using NUnit.Framework;

namespace UtilityAI.Tests
{
    /** <summary>Builders and reads for reasoners with subjects.</summary> */
    public static class Targets
    {
        #region Public API

        /** <summary>An option on these subjects, factored by each one's factor; none given, it takes no subject.</summary> */
        public static Option<ProbeContext, ProbeAction, ProbeSubject> Option(string id, float weight = 1f,
            params ProbeSubject[] subjects)
        {
            var option = new Option<ProbeContext, ProbeAction, ProbeSubject>(id, new ProbeAction(id)) { Weight = weight };
            if (subjects.Length == 0) return option;
            option.Subjects = new SubjectList(subjects);
            option.Considerations.Add(new SubjectFactor());
            return option;
        }

        /** <summary>A reasoner in this order, weighing subjects by their worth.</summary> */
        public static Reasoner<ProbeContext, ProbeAction, ProbeSubject> Reasoner(ChoiceOrder order,
            params Option<ProbeContext, ProbeAction, ProbeSubject>[] options)
        {
            var reasoner = new Reasoner<ProbeContext, ProbeAction, ProbeSubject>
            {
                Order = order,
                SubjectWeight = new OwnWorth()
            };
            reasoner.Options.AddRange(options);
            return reasoner;
        }

        /** <summary>The newest record's odds of an option on a subject, or on any.</summary> */
        public static float Odds(AgentMemory memory, string id, string subject = null)
        {
            var found = memory.Log[0].Candidates
                .Where(candidate => candidate.OptionId == id && (subject == null || candidate.SubjectLabel == subject))
                .ToList();
            Assert.That(found, Is.Not.Empty, $"The record has no candidate '{id}' on '{subject}'.");
            return found.Sum(candidate => candidate.Odds);
        }

        #endregion
    }
}
