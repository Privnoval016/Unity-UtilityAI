namespace UtilityAI.Tests
{
    /** <summary>A modifier applying one change to one option id.</summary> */
    public sealed class Change : IOptionModifier<ProbeContext, ProbeAction>
    {
        #region Private Fields

        private readonly string _id;
        private readonly OptionModification _change;

        #endregion

        #region Properties

        /** <summary>The name recorded.</summary> */
        public string Label => "change";

        #endregion

        #region Public API

        /** <summary>Applies the change to that id.</summary> */
        public Change(string id, OptionModification change)
        {
            _id = id;
            _change = change;
        }

        /** <summary>The change for the id, none for others.</summary> */
        public OptionModification Modify(ProbeContext context, string optionId, ProbeAction action) =>
            optionId == _id ? _change : OptionModification.None;

        #endregion
    }
}
