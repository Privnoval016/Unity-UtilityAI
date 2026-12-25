namespace UtilityAI.EditorTools
{
    /** <summary>Names as menu items: Unity reads some characters as submenus or shortcuts.</summary> */
    public static class MenuText
    {
        #region Public API

        /** <summary>The name with those characters swapped for lookalikes.</summary> */
        public static string Safe(string name) => string.IsNullOrEmpty(name)
            ? name
            : name.Replace('/', '∕').Replace('#', '＃').Replace('%', '％').Replace('&', '＆');

        #endregion
    }
}
