using System.Collections.Generic;
using Extensions.Utils;

namespace UtilityAI.EditorTools
{
    /** <summary>What is likely wrong in an authored reasoner. Reads it only.</summary> */
    public static class ReasonerValidation
    {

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
                    messages.Add(new ValidationMessage(Above(path), $"Option {i + 1} is empty. Remove the entry.", i));
                    continue;
                }

                var where = path + Name(option);
                var first = messages.Count;
                CheckId(options, i, where, messages);
                CheckLimitIds(option, ids, where, messages);
                if (!AsksByAction(reasoner)) CheckShadowed(options, option, where, messages);
                CheckShared(option, where, shared, holders, messages);
                CheckOption(option, where, messages);
                CheckChild(option, where, above, messages);
                for (var j = first; j < messages.Count; j++) messages[j] = messages[j].At(i);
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
            var onlyIndex = -1;
            for (var i = 0; i < options.Count; i++)
            {
                var option = options[i];
                if (option == null) continue;
                only = option;
                onlyIndex = i;
                if (option.IsFallback) fallbacks++;
                else if (!option.AuthoredGate.IsSet) ungated = true;
            }

            for (var i = 0; i < sources.Count; i++)
                if (!sources[i].IsSet)
                    messages.Add(new ValidationMessage(Above(path), $"Source {i + 1} is empty. Pick a type or remove it."));

            if (fallbacks == 0 && !ungated && sources.Count == 0)
                messages.Add(new ValidationMessage(Above(path),
                    "No fallback and nothing ungated, so it can choose nothing. Mark a fallback or clear one gate."));
            if (reasoner.Order != ChoiceOrder.OptionFirst && !HasSubjects(reasoner))
                messages.Add(new ValidationMessage(Above(path),
                    "Its order chooses by subject but nothing gives one. Give options Subjects, set Action Subjects, or use Option First."));
            if (fallbacks > 1)
                messages.Add(new ValidationMessage(Above(path), "More than one fallback. Clear Fallback on all but one."));
            if (options.Count == 1 && sources.Count == 0 && only != null && only.Limits.MostInARow == 1)
                messages.Add(new ValidationMessage(path + Name(only),
                    "has Most In A Row 1 as the only option, leaving every other decision empty. Raise it or add an option.",
                    onlyIndex));
        }

        /** <summary>Whether anything in it, nested ones too, gives subjects.</summary> */
        public static bool HasSubjects(IAuthoredReasoner reasoner)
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
                messages.Add(new ValidationMessage(where, "has no id. Give it a new one.", needsId: true));
                return;
            }

            for (var i = 0; i < index; i++)
                if (options[i] != null && options[i].Id == id)
                {
                    messages.Add(new ValidationMessage(where,
                        $"has the same id as '{Name(options[i])}'. Give it a new one.", needsId: true));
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
                    $"has {field} entry {i + 1}, which names no option here. Pick an option or remove the entry."));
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
                    $"can never win: '{Name(other)}' is always usable in a higher tier. Raise this tier, or gate or limit '{Name(other)}'."));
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
                    $"has a {field} that is the same instance as one on '{holders[held]}', so editing one edits both. Pick its type again.",
                    advanced: field == "subjects" || field == "subject worth"));
                return;
            }

            seen.Add(part);
            holders.Add(where);
        }

        private static void CheckOption(IAuthoredOption option, string where, List<ValidationMessage> messages)
        {
            if (!option.AuthoredAction.IsSet && option.AuthoredChild == null && option.AuthoredChildAsset == null)
                messages.Add(new ValidationMessage(where, "does nothing. Give it an action or a child."));

            for (var i = 0; i < option.AuthoredBoosts.Count; i++)
                if (option.AuthoredBoosts[i] == null || !option.AuthoredBoosts[i].AuthoredCondition.IsSet)
                    messages.Add(new ValidationMessage(where,
                        $"has tier boost {i + 1} with no condition, so it never applies. Pick one or remove the boost."));

            var considerations = option.AuthoredConsiderations;
            for (var i = 0; i < considerations.Count; i++)
                CheckConsideration(considerations[i], i + 1, where, messages);
        }

        private static void CheckConsideration(AuthoredPart consideration, int number, string where,
            List<ValidationMessage> messages)
        {
            if (!consideration.IsSet)
            {
                messages.Add(new ValidationMessage(where,
                    $"has an empty consideration {number}. Pick a type or remove it."));
                return;
            }

            var conditional = consideration.Capability<IConditionalConsideration>();
            var ranged = consideration.Capability<IRangedConsideration>();
            var label = conditional?.AuthoredLabel ?? ranged?.AuthoredLabel;
            var has = "has consideration " + (string.IsNullOrEmpty(label) ? number.ToString() : $"'{label}'");
            if (conditional != null && !conditional.AuthoredCondition.IsSet)
                messages.Add(new ValidationMessage(where, $"{has} with no condition. Pick one."));

            if (ranged == null) return;
            if (!ranged.AuthoredReading.IsSet)
                messages.Add(new ValidationMessage(where, $"{has} with no reading. Pick one."));
            if (ranged.Min > ranged.Max)
                messages.Add(new ValidationMessage(where,
                    $"{has} whose Min is above Max. Swap them, or invert the curve."));
            else if (ranged.Min == ranged.Max)
                messages.Add(new ValidationMessage(where,
                    $"{has} whose Min equals Max, so it is a step there. Widen the range."));
            if (new AuthoredPart(ranged.Curve).Capability<IAuthoredCurve>()?.IsBlank == true)
                messages.Add(new ValidationMessage(where, $"{has} whose curve has no keys and reads as 1. Draw it."));
        }

        private static void CheckChild(IAuthoredOption option, string where, List<IAuthoredReasoner> above,
            List<ValidationMessage> messages)
        {
            var child = option.AuthoredChildAsset ?? option.AuthoredChild;
            if (child == null) return;
            if (above.ReferenceIndexOf(child) >= 0)
                messages.Add(new ValidationMessage(where, "reaches itself and is dropped. Point its child elsewhere."));
            else if (above.Count >= ReasonerLimits.MaxDepth)
                messages.Add(new ValidationMessage(where, $"nests deeper than {ReasonerLimits.MaxDepth} reasoners. Flatten the choices."));
            else if (option.AuthoredChildAsset == null)
                Check(child, where + AgentMemory.PathSeparator, above, messages);
        }

        /** <summary>Whether subjects are asked by action here: they never are under Option First.</summary> */
        private static bool AsksByAction(IAuthoredReasoner reasoner) =>
            reasoner.Order != ChoiceOrder.OptionFirst && reasoner.AuthoredActionSubjects.IsSet;

        private static string Above(string path) => path.TrimEnd(AgentMemory.PathSeparator[0]);

        private static string Name(IAuthoredOption option) =>
            string.IsNullOrEmpty(option.Label) ? "Unnamed option" : option.Label;

        #endregion
    }
}
