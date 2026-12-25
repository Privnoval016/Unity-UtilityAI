using System.Collections.Generic;

namespace UtilityAI.EditorTools
{
    /** <summary>What an option's view needs to know about the reasoner it is drawn in.</summary> */
    internal sealed class ReasonerContext
    {
        #region Properties

        /** <summary>The ids its limits can name.</summary> */
        public List<IdChoice> Choices { get; }
        /** <summary>Its findings.</summary> */
        public List<ValidationMessage> Messages { get; }
        /** <summary>Its order.</summary> */
        public ChoiceOrder Order { get; }
        /** <summary>Whether options with no subjects of their own are asked about theirs.</summary> */
        public bool SubjectsByAction { get; }

        #endregion

        #region Public API

        /** <summary>What a reasoner gives its options' views.</summary> */
        public ReasonerContext(IAuthoredReasoner reasoner)
        {
            Choices = IdChoices.For(reasoner);
            Messages = ReasonerValidation.Validate(reasoner);
            Order = reasoner?.Order ?? ChoiceOrder.OptionFirst;
            SubjectsByAction = Order != ChoiceOrder.OptionFirst && reasoner != null && reasoner.AuthoredActionSubjects.IsSet;
        }

        #endregion
    }
}
