namespace UtilityAI.Samples
{
    /** <summary>What a villager knows when deciding. Needs run from 0, met, to 1, pressing.</summary> */
    public sealed class DayContext
    {
        #region Properties

        /** <summary>Hunger.</summary> */
        public float Hunger { get; set; }

        /** <summary>Tiredness.</summary> */
        public float Tiredness { get; set; }

        /** <summary>Hour of the day, 0 to 24.</summary> */
        public float Hour { get; set; } = 12f;

        /** <summary>Whether a fridge is within reach.</summary> */
        public bool NearFridge { get; set; }

        /** <summary>Whether a bed is within reach.</summary> */
        public bool NearBed { get; set; }

        #endregion
    }
}
