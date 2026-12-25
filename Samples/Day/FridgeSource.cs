using System;
using System.Collections.Generic;

namespace UtilityAI.Samples
{
    /** <summary>A fridge offers a meal. The option is made once and offered while it is in reach.</summary> */
    [Serializable]
    public sealed class FridgeSource : IOptionSource<DayContext, SampleAction, NoSubject>
    {
        #region Private Fields

        [NonSerialized] private Option<DayContext, SampleAction, NoSubject> _option;

        #endregion

        #region Properties

        /** <summary>Prefixes the option's id.</summary> */
        public string Id => "fridge";

        #endregion

        #region Public API

        /** <summary>Offers the option while in reach.</summary> */
        public void Collect(DayContext context, List<Option<DayContext, SampleAction, NoSubject>> options)
        {
            if (context.NearFridge) options.Add(_option ??= Build());
        }

        #endregion

        #region Helpers

        private static Option<DayContext, SampleAction, NoSubject> Build()
        {
            var eat = new Option<DayContext, SampleAction, NoSubject>("eat", new SampleAction("Eat")) { Label = "Eat" };
            eat.Considerations.Add(new CurveConsideration<DayContext>(new HungerReading(), new PowerCurve(2f)));
            eat.TierBoosts.Add(new TierBoost<DayContext>(new IsStarving(), 1));
            return eat;
        }

        #endregion
    }
}
