using System.Collections.Generic;

namespace UtilityAI.Tests
{
    /** <summary>A source of a fixed list.</summary> */
    public sealed class ListSource : IOptionSource<ProbeContext, ProbeAction, NoSubject>
    {
        #region Private Fields

        private readonly Option<ProbeContext, ProbeAction, NoSubject>[] _options;

        #endregion

        #region Properties

        /** <summary>The id prefix.</summary> */
        public string Id { get; }

        #endregion

        #region Public API

        /** <summary>A source offering these options.</summary> */
        public ListSource(string id, params Option<ProbeContext, ProbeAction, NoSubject>[] options)
        {
            Id = id;
            _options = options;
        }

        /** <summary>Adds the options.</summary> */
        public void Collect(ProbeContext context, List<Option<ProbeContext, ProbeAction, NoSubject>> options)
        {
            for (var i = 0; i < _options.Length; i++) options.Add(_options[i]);
        }

        #endregion
    }
}
