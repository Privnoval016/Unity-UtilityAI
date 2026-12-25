using System.Collections.Generic;
using Extensions.Utils;

namespace UtilityAI.EditorTools
{
    /** <summary>What is likely wrong in an authored reasoner. Reads it only.</summary> */
    public static class ReasonerValidation
    {
        private const int MaxDepth = 8;

        #region Public API

        /** <summary>Every finding in a reasoner and its inline children. Child assets are checked as assets.</summary> */
        public static List<ValidationMessage> Validate(IAuthoredReasoner reasoner)
        {
            var messages = new List<ValidationMessage>();
            if (reasoner != null) Check(reasoner, string.Empty, new List<IAuthoredReasoner>(), messages);
            return messages;
        }

        /** <summary>The findings that concern one option alone.</summary> */
        public static List<ValidationMessage> ValidateOption(IAuthoredOption option)
        {
            var messages = new List<ValidationMessage>();
            if (option != null) CheckOption(option, Name(option), messages);
            return messages;
        }

        #endregion

        #region Helpers

        private static void Check(IAuthoredReasoner reasoner, string path, List<IAuthoredReasoner> above,
            List<ValidationMessage> messages)
        {
            above.Add(reasoner);
            var options = reasoner.AuthoredOptions;
            CheckWhole(reasoner, path, messages);
            var ids = IdChoices.For(reasoner);
            var shared = new List<AuthoredPart>();
            var holders = new List<string>();

            for (var i = 0; i < options.Count; i++)
            {
                var option = options[i];
                if (option == null)
                {
                    messages.Add(new ValidationMessage(path, $"Option {i + 1} is empty. Remove the entry."));
                    continue;
                }

                var where = path + Name(option);
                CheckId(options, i, where, messages);
                CheckLimitIds(option, ids, where, messages);
                if (!reasoner.AuthoredActionSubjects.IsSet) CheckShadowed(options, option, where, messages);
                CheckShared(option, where, shared, holders, messages);
                CheckOption(option, where, messages);
                CheckChild(option, where, above, messages);
            }

            above.RemoveAt(above.Count - 1);
        }

        private static void CheckWhole(IAuthoredReasoner reasoner, string path, List<ValidationMessage> messages)
        {
            var options = reasoner.AuthoredOptions;
            var sources = reasoner.AuthoredSources;
            var fallbacks = 0;
            var ungated = false;
            var only = default(IAuthoredOption);
            for (var i = 0; i < options.Count; i++)
            {
                var option = options[i];
                if (option == null) continue;
                only = option;
                if (option.IsFallback) fallbacks++;
                else if (!option.AuthoredGate.IsSet) ungated = true;
            }

            for (var i = 0; i < sources.Count; i++)
                if (!sources[i].IsSet)
                    messages.Add(new ValidationMessage(path, $"Source {i + 1} is empty. Pick a type or remove it."));

            if (fallbacks == 0 && !ungated && sources.Count == 0)
                messages.Add(new ValidationMessage(path,
                    "No fallback and nothing ungated, so it can choose nothing. Mark a fallback or clear one gate."));
            if (reasoner.Order != ChoiceOrder.OptionFirst && !HasSubjects(reasoner))
                messages.Add(new ValidationMessage(path,
                    "Its order chooses by subject but nothing gives one. Give options Subjects, set Action Subjects, or use Option First."));
            if (fallbacks > 1)
                messages.Add(new ValidationMessage(path, "More than one fallback. Clear the flag on all but one."));
            if (options.Count == 1 && sources.Count == 0 && only != null && only.Limits.MostInARow == 1)
                messages.Add(new ValidationMessage(path + Name(only),
                    "Most In A Row 1 on the only option leaves every other decision empty. Raise it or add an option."));
        }

        private static bool HasSubjects(IAuthoredReasoner reasoner)
        {
            if (reasoner.AuthoredActionSubjects.IsSet || reasoner.AuthoredSources.Count > 0) return true;
            var options = reasoner.AuthoredOptions;
            for (var i = 0; i < options.Count; i++)
                if (options[i] != null && options[i].AuthoredSubjects.IsSet)
                    return true;
            return false;
        }

        private static void CheckId(IReadOnlyList<IAuthoredOption> options, int index, string where,
            List<ValidationMessage> messages)
        {
            var id = options[index].Id;
            if (string.IsNullOrEmpty(id))
            {
                messages.Add(new ValidationMessage(where, "Has no id. Copy the option and remove this one."));
                return;
            }

            for (var i = 0; i < index; i++)
                if (options[i] != null && options[i].Id == id)
                {
                    messages.Add(new ValidationMessage(where,
                        $"Has the same id as '{Name(options[i])}'. Copy the option and remove this one."));
                    return;
                }
        }

        private static void CheckLimitIds(IAuthoredOption option, List<IdChoice> ids, string where,
            List<ValidationMessage> messages)
        {
            CheckNamed(option.Limits.OnlyAfter, "Only After", ids, where, messages);
            CheckNamed(option.Limits.NeverAfter, "Never After", ids, where, messages);
        }

        private static void CheckNamed(List<string> named, string field, List<IdChoice> ids, string where,
            List<ValidationMessage> messages)
        {
            for (var i = 0; i < named.Count; i++)
            {
                var id = named[i];
                if (!string.IsNullOrEmpty(id) && (id.Contains(":") || ids.Exists(choice => choice.Id == id))) continue;
                messages.Add(new ValidationMessage(where,
                    $"{field} entry {i + 1} names no option here. Pick an option or remove the entry."));
            }
        }

        private static void CheckShadowed(IReadOnlyList<IAuthoredOption> options, IAuthoredOption option, string where,
            List<ValidationMessage> messages)
        {
            if (option.IsFallback) return;
            var highest = option.Tier;
            for (var i = 0; i < option.AuthoredBoosts.Count; i++)
                if (option.AuthoredBoosts[i] != null && option.AuthoredBoosts[i].AuthoredCondition.IsSet && option.AuthoredBoosts[i].Amount > 0)
                    highest += option.AuthoredBoosts[i].Amount;

            for (var i = 0; i < options.Count; i++)
            {
                var other = options[i];
                if (other == null || ReferenceEquals(other, option) || !AlwaysUsable(other)) continue;
                if (other.Tier <= highest) continue;
                messages.Add(new ValidationMessage(where,
                    $"Can never win: '{Name(other)}' is always usable in a higher tier. Raise this tier, or gate or limit '{Name(other)}'."));
                return;
            }
        }

        private static bool AlwaysUsable(IAuthoredOption option) =>
            !option.IsFallback && option.Weight > 0f && !option.AuthoredGate.IsSet && !option.AuthoredSubjects.IsSet
            && option.AuthoredConsiderations.Count == 0 && option.AuthoredBoosts.Count == 0
            && option.AuthoredAction.IsSet && option.AuthoredChild == null && option.AuthoredChildAsset == null
            && Unlimited(option.Limits);

        private static bool Unlimited(OptionLimits limits) =>
            limits.PerLifetime <= 0 && limits.CooldownCommits <= 0 && limits.CooldownSeconds <= 0f
            && limits.MostInARow <= 0 && limits.OnlyAfter.Count == 0 && limits.NeverAfter.Count == 0;

        private static void CheckShared(IAuthoredOption option, string where, List<AuthoredPart> seen, List<string> holders,
            List<ValidationMessage> messages)
        {
            Claim(option.AuthoredGate, where, "gate", seen, holders, messages);
            Claim(option.AuthoredAction, where, "action", seen, holders, messages);
            Claim(new AuthoredPart(option.AuthoredChild), where, "child", seen, holders, messages);
            Claim(option.AuthoredSubjects, where, "subjects", seen, holders, messages);
            Claim(option.AuthoredSubjectWeight, where, "subject worth", seen, holders, messages);
            for (var i = 0; i < option.AuthoredBoosts.Count; i++)
                Claim(option.AuthoredBoosts[i]?.AuthoredCondition ?? default, where, "boost condition", seen, holders, messages);
            var considerations = option.AuthoredConsiderations;
            for (var i = 0; i < considerations.Count; i++)
            {
                var consideration = considerations[i];
                Claim(consideration, where, "consideration", seen, holders, messages);
                var ranged = consideration.Capability<IRangedConsideration>();
                if (ranged == null) continue;
                Claim(ranged.AuthoredReading, where, "reading", seen, holders, messages);
                Claim(new AuthoredPart(ranged.Curve), where, "curve", seen, holders, messages);
            }
        }

        private static void Claim(AuthoredPart part, string where, string field, List<AuthoredPart> seen,
            List<string> holders, List<ValidationMessage> messages)
        {
            if (!part.IsSet) return;
            var held = seen.FindIndex(part.SameAs);
            if (held >= 0)
            {
                messages.Add(new ValidationMessage(where,
                    $"Its {field} is the same instance as one on '{holders[held]}', so editing one edits both. Pick its type again."));
                return;
            }

            seen.Add(part);
            holders.Add(where);
        }

        private static void CheckOption(IAuthoredOption option, string where, List<ValidationMessage> messages)
        {
            if (!option.AuthoredAction.IsSet && option.AuthoredChild == null && option.AuthoredChildAsset == null)
                messages.Add(new ValidationMessage(where, "Does nothing. Give it an action or a child."));

            for (var i = 0; i < option.AuthoredBoosts.Count; i++)
                if (option.AuthoredBoosts[i] == null || !option.AuthoredBoosts[i].AuthoredCondition.IsSet)
                    messages.Add(new ValidationMessage(where,
                        $"Tier boost {i + 1} has no condition, so it never applies. Pick one or remove the boost."));

            var considerations = option.AuthoredConsiderations;
            for (var i = 0; i < considerations.Count; i++)
                CheckConsideration(considerations[i], i + 1, where, messages);
        }

        private static void CheckConsideration(AuthoredPart consideration, int number, string where,
            List<ValidationMessage> messages)
        {
            var name = $"Consideration {number}";
            if (!consideration.IsSet)
            {
                messages.Add(new ValidationMessage(where, $"{name} is empty. Pick a type or remove it."));
                return;
            }

            var conditional = consideration.Capability<IConditionalConsideration>();
            if (conditional != null && !conditional.AuthoredCondition.IsSet)
                messages.Add(new ValidationMessage(where, $"{name} has no condition. Pick one."));

            var ranged = consideration.Capability<IRangedConsideration>();
            if (ranged == null) return;
            if (!ranged.AuthoredReading.IsSet)
                messages.Add(new ValidationMessage(where, $"{name} has no reading. Pick one."));
            if (ranged.Min > ranged.Max)
                messages.Add(new ValidationMessage(where,
                    $"{name}'s Min is above its Max and they are swapped. Swap them, or invert the curve."));
            else if (ranged.Min == ranged.Max)
                messages.Add(new ValidationMessage(where,
                    $"{name}'s Min equals its Max, so it is a step there. Widen the range."));
            if (new AuthoredPart(ranged.Curve).Capability<IAuthoredCurve>()?.IsBlank == true)
                messages.Add(new ValidationMessage(where, $"{name}'s curve has no keys and reads as 1. Draw it."));
        }

        private static void CheckChild(IAuthoredOption option, string where, List<IAuthoredReasoner> above,
            List<ValidationMessage> messages)
        {
            var child = option.AuthoredChildAsset ?? option.AuthoredChild;
            if (child == null) return;
            if (above.ReferenceIndexOf(child) >= 0)
                messages.Add(new ValidationMessage(where, "Reaches itself and is dropped. Point its child elsewhere."));
            else if (above.Count >= MaxDepth)
                messages.Add(new ValidationMessage(where, "Nests deeper than eight reasoners. Flatten the choices."));
            else if (option.AuthoredChildAsset == null)
                Check(child, where + "/", above, messages);
        }

        private static string Name(IAuthoredOption option) =>
            string.IsNullOrEmpty(option.Label) ? "Unnamed option" : option.Label;

        #endregion
    }
}
