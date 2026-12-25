using System;

namespace UtilityAI
{
    /** <summary>The default rolls: a sequence fixed by its seed.</summary> */
    public sealed class SeededRandom : IRandom
    {
        #region Private Fields

        private readonly Random _random;

        #endregion

        #region Public API

        /** <summary>A sequence seeded from the tick count.</summary> */
        public SeededRandom() : this(Environment.TickCount) { }

        /** <summary>The sequence of this seed.</summary> */
        public SeededRandom(int seed) => _random = new Random(seed);

        /** <summary>The next roll, from 0 to 1.</summary> */
        public float Roll() => (float)_random.NextDouble();

        #endregion
    }
}
