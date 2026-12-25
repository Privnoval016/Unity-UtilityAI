using System.Collections.Generic;
using NUnit.Framework;

namespace UtilityAI.Tests
{
    /** <summary>Rolls queued by the test; an unexpected draw fails it.</summary> */
    public sealed class ScriptedRandom : IRandom
    {
        #region Private Fields

        private readonly Queue<float> _rolls = new();

        #endregion

        #region Properties

        /** <summary>Rolls queued and not yet drawn.</summary> */
        public int Left => _rolls.Count;

        #endregion

        #region Public API

        /** <summary>A source of these rolls.</summary> */
        public ScriptedRandom(params float[] rolls)
        {
            foreach (var roll in rolls) _rolls.Enqueue(roll);
        }

        /** <summary>The next queued roll.</summary> */
        public float Roll()
        {
            if (_rolls.Count == 0) Assert.Fail("A roll was drawn that the test did not expect.");
            return _rolls.Dequeue();
        }

        #endregion
    }
}
