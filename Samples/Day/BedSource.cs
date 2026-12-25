using System;
using System.Collections.Generic;

namespace UtilityAI.Samples
{
    /** <summary>A bed offers sleep. The option is made once and offered while it is in reach.</summary> */
    [Serializable]
    public sealed class BedSource : IOptionSource<DayContext, SampleAction, NoSubject>
    {
        #region Private Fields

        [NonSerialized] private Option<DayContext, SampleAction, NoSubject> _option;

        #endregion

        #region Properties

        /** <summary>Prefixes the option's id.</summary> */
        public string Id => "bed";

        #endregion

        #region Public API

        /** <summary>Offers the option while in reach.</summary> */
        public void Collect(DayContext context, List<Option<DayContext, SampleAction, NoSubject>> options)
        {
            if (context.NearBed) options.Add(_option ??= Build());
        }

        #endregion

        #region Helpers

        private static Option<DayContext, SampleAction, NoSubject> Build()
        {
            var sleep = new Option<DayContext, SampleAction, NoSubject>("sleep", new SampleAction("Sleep")) { Label = "Sleep" };
            sleep.Considerations.Add(new CurveConsideration<DayContext>(new TirednessReading()));
            sleep.Considerations.Add(new ConditionConsideration<DayContext>(new IsNight(), 1f, 0.2f));
            return sleep;
        }

        #endregion
    }
}
