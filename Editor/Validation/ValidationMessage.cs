namespace UtilityAI.EditorTools
{
    /** <summary>One finding: where it is, and what is wrong and what to change.</summary> */
    public readonly struct ValidationMessage
    {
        #region Properties

        /** <summary>The option's path of names; empty for the reasoner itself.</summary> */
        public string Where { get; }

        /** <summary>What is wrong and what to change.</summary> */
        public string Text { get; }

        #endregion

        #region Public API

        /** <summary>A finding.</summary> */
        public ValidationMessage(string where, string text)
        {
            Where = where;
            Text = text;
        }

        /** <summary>The place and the text on one line.</summary> */
        public override string ToString() => string.IsNullOrEmpty(Where) ? Text : Where + ": " + Text;

        #endregion
    }
}
