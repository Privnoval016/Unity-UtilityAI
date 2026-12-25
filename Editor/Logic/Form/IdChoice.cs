namespace UtilityAI.EditorTools
{
    /** <summary>An option id a limit can name, with the name shown for it.</summary> */
    public readonly struct IdChoice
    {
        #region Properties

        /** <summary>The id, with its nesting path.</summary> */
        public string Id { get; }

        /** <summary>The names along the path.</summary> */
        public string Label { get; }

        #endregion

        #region Public API

        /** <summary>A choice.</summary> */
        public IdChoice(string id, string label)
        {
            Id = id;
            Label = label;
        }

        #endregion
    }
}
