namespace UtilityAI.EditorTools
{
    /** <summary>One finding: where it is, and what is wrong and what to change.</summary> */
    public readonly struct ValidationMessage
    {
        #region Properties

        /** <summary>The option's path of names; empty for the reasoner itself.</summary> */
        public string Where { get; }

        /** <summary>What is wrong and what to change; it follows the name when it starts in lower case.</summary> */
        public string Text { get; }

        /** <summary>The index of the option in the validated reasoner it belongs to, or -1.</summary> */
        public int Option { get; }

        /** <summary>Whether the field at fault sits in the option's Advanced section.</summary> */
        public bool Advanced { get; }

        /** <summary>Whether giving the option a new id answers it.</summary> */
        public bool NeedsId { get; }

        /** <summary>Whether it is an option of a child's that owns it, under the option indexed here.</summary> */
        public bool Nested { get; }

        #endregion

        #region Public API

        /** <summary>A finding.</summary> */
        public ValidationMessage(string where, string text, int option = -1, bool advanced = false,
            bool needsId = false, bool nested = false)
        {
            Where = where;
            Text = text;
            Option = option;
            Advanced = advanced;
            NeedsId = needsId;
            Nested = nested;
        }

        /** <summary>The same finding, belonging to an option.</summary> */
        public ValidationMessage At(int option) => new(Where, Text, option, Advanced, NeedsId, Option >= 0);

        /** <summary>The quoted place and the text on one line.</summary> */
        public override string ToString()
        {
            if (string.IsNullOrEmpty(Where)) return Text;
            var follows = Text.Length > 0 && char.IsLower(Text[0]);
            return "'" + Where + (follows ? "' " : "': ") + Text;
        }

        #endregion
    }
}
