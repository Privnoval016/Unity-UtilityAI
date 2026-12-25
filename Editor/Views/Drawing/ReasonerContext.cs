using System.Collections.Generic;

namespace UtilityAI.EditorTools
{
    /** <summary>What an option's view needs to know about the reasoner it is drawn in.</summary> */
    internal sealed class ReasonerContext
    {
        #region Properties

        public List<IdChoice> Choices { get; }
        public List<ValidationMessage> Messages { get; }
        public ChoiceOrder Order { get; }
        public bool SubjectsByAction { get; }

        #endregion

        #region Public API

        public ReasonerContext(IAuthoredReasoner reasoner)
        {
            Choices = IdChoices.For(reasoner);
            Messages = ReasonerValidation.Validate(reasoner);
            Order = reasoner?.Order ?? ChoiceOrder.OptionFirst;
            SubjectsByAction = reasoner != null && reasoner.AuthoredActionSubjects.IsSet;
        }

        #endregion
    }
}
