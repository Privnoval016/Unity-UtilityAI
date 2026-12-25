using System;
using System.Collections.Generic;

namespace UtilityAI.EditorTools
{
    /**
     * <summary>How a host wants reasoners drawn: which fields to leave out and what to call others, by serialized field
     * name (<see cref="ReasonerFields"/>). It holds for nested reasoners too.</summary>
     */
    public sealed class ReasonerForm
    {
        #region Private Fields

        private readonly HashSet<string> _hidden = new();

        /** <summary>Keyed by a serialized field name, resolving to the name shown.</summary> */
        private readonly Dictionary<string, string> _names = new();

        #endregion

        #region Properties

        /** <summary>Set by a host that counts choices and no seconds: what is measured in seconds is left out.</summary> */
        public bool Untimed { get; set; }

        /** <summary>Which types the type menus list; null lists all.</summary> */
        public Func<Type, bool> Offers { get; set; }

        /** <summary>Makes the action a newly added option starts with; null starts it empty.</summary> */
        public Func<object> NewAction { get; set; }

        #endregion

        #region Public API

        /** <summary>Leaves fields out.</summary> */
        public ReasonerForm Hide(params string[] fields)
        {
            foreach (var field in fields) _hidden.Add(field);
            return this;
        }

        /** <summary>Shows a field under another name.</summary> */
        public ReasonerForm Rename(string field, string name)
        {
            _names[field] = name;
            return this;
        }

        /** <summary>Whether a field is drawn.</summary> */
        public bool Shows(string field) =>
            !_hidden.Contains(field)
            && !(Untimed && (field == ReasonerFields.CooldownSeconds || field == ReasonerFields.CommitTime));

        /** <summary>The host's name for a field, else the drawers' own; null keeps the field's.</summary> */
        public string NameOf(string field) => _names.TryGetValue(field, out var name) ? name : FieldNames.Option(field);

        #endregion
    }
}
