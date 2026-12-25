using Extensions.Logic;
using NUnit.Framework;

namespace UtilityAI.Isolation.Tests
{
    /** <summary>The package builds and decides with nothing but itself and Extensions.</summary> */
    public sealed class IsolationTests
    {
        private sealed class Situation
        {
            public bool Open;
        }

        private sealed class Deed { }

        private sealed class IsOpen : ICondition<Situation>
        {
            public bool Evaluate(Situation context) => context.Open;
        }

        #region Public API

        [Test]
        public void AReasoner_IsBuiltAndDecides()
        {
            var deed = new Deed();
            var reasoner = new Reasoner<Situation, Deed>();
            reasoner.Options.Add(new Option<Situation, Deed, NoSubject>("go", deed) { Gate = new IsOpen() });
            var memory = new AgentMemory();
            var random = new SeededRandom(1);

            var shut = reasoner.Decide(new Situation(), memory, random);
            var open = reasoner.Decide(new Situation { Open = true }, memory, random);

            Assert.That(shut.Kind, Is.EqualTo(DecisionKind.Nothing));
            Assert.That(open.Action, Is.SameAs(deed));
        }

        #endregion
    }
}
