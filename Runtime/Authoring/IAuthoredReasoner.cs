using System;
using System.Collections.Generic;

namespace UtilityAI
{
    /** <summary>A reasoner as authored, for tools that don't know its type arguments.</summary> */
    public interface IAuthoredReasoner
    {
        /** <summary>The options, in roll order; entries may be null.</summary> */
        IReadOnlyList<IAuthoredOption> AuthoredOptions { get; }

        /** <summary>The option sources; entries may be null.</summary> */
        IReadOnlyList<AuthoredPart> AuthoredSources { get; }

        /** <summary>What an option source of this reasoner is.</summary> */
        Type AuthoredSourceType { get; }

        /** <summary>The reasoner's subject worth.</summary> */
        AuthoredPart AuthoredSubjectWeight { get; }

        /** <summary>The subjects by action.</summary> */
        AuthoredPart AuthoredActionSubjects { get; }

        /** <summary>Whether the option or its subject is chosen first.</summary> */
        ChoiceOrder Order { get; }
    }
}
