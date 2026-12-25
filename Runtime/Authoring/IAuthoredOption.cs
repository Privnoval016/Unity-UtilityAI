using System;
using System.Collections.Generic;

namespace UtilityAI
{
    /** <summary>An option as authored, for tools that don't know its type arguments.</summary> */
    public interface IAuthoredOption
    {
        /** <summary>What a child asset of this option is.</summary> */
        Type AuthoredChildAssetType { get; }

        /** <summary>The stable key.</summary> */
        string Id { get; }

        /** <summary>The name.</summary> */
        string Label { get; }

        /** <summary>The base tier.</summary> */
        int Tier { get; }

        /** <summary>The base weight.</summary> */
        float Weight { get; }

        /** <summary>Whether it is the fallback.</summary> */
        bool IsFallback { get; }

        /** <summary>The limits.</summary> */
        OptionLimits Limits { get; }

        /** <summary>The gate.</summary> */
        AuthoredPart AuthoredGate { get; }

        /** <summary>The action.</summary> */
        AuthoredPart AuthoredAction { get; }

        /** <summary>The inline nested reasoner.</summary> */
        IAuthoredReasoner AuthoredChild { get; }

        /** <summary>The nested reasoner of the child asset.</summary> */
        IAuthoredReasoner AuthoredChildAsset { get; }

        /** <summary>The tier boosts.</summary> */
        IReadOnlyList<IAuthoredBoost> AuthoredBoosts { get; }

        /** <summary>The considerations; entries may be null.</summary> */
        IReadOnlyList<AuthoredPart> AuthoredConsiderations { get; }

        /** <summary>The subject source.</summary> */
        AuthoredPart AuthoredSubjects { get; }

        /** <summary>The subject worth override.</summary> */
        AuthoredPart AuthoredSubjectWeight { get; }
    }
}
