using System.Collections.Generic;
using CharacterKit.Core;
using NUnit.Framework;

namespace CharacterKit.Tests
{
    public class StateMachineTests
    {
        private class RecordingState : IState
        {
            private readonly string _name;
            private readonly List<string> _log;

            public RecordingState(string name, List<string> log)
            {
                _name = name;
                _log = log;
            }

            public void Enter() => _log.Add(_name + ".Enter");
            public void Tick(float deltaTime) => _log.Add(_name + ".Tick");
            public void Exit() => _log.Add(_name + ".Exit");
        }

        private List<string> _log;
        private StateMachine _machine;
        private RecordingState _a;
        private RecordingState _b;

        [SetUp]
        public void SetUp()
        {
            _log = new List<string>();
            _machine = new StateMachine();
            _a = new RecordingState("A", _log);
            _b = new RecordingState("B", _log);
        }

        [Test]
        public void ChangeState_ExitsPreviousBeforeEnteringNext()
        {
            _machine.ChangeState(_a);
            _machine.ChangeState(_b);

            CollectionAssert.AreEqual(new[] { "A.Enter", "A.Exit", "B.Enter" }, _log);
        }

        [Test]
        public void ChangeState_IgnoresSameState()
        {
            _machine.ChangeState(_a);
            _machine.ChangeState(_a);

            CollectionAssert.AreEqual(new[] { "A.Enter" }, _log);
        }

        [Test]
        public void ChangeState_IgnoresNull()
        {
            _machine.ChangeState(_a);
            _machine.ChangeState(null);

            Assert.AreSame(_a, _machine.CurrentState);
        }

        [Test]
        public void ChangeState_TracksPreviousState()
        {
            _machine.ChangeState(_a);
            _machine.ChangeState(_b);

            Assert.AreSame(_a, _machine.PreviousState);
            Assert.AreSame(_b, _machine.CurrentState);
        }

        [Test]
        public void ChangeState_RaisesStateChangedWithPreviousAndNext()
        {
            IState previous = null;
            IState next = null;
            _machine.OnStateChanged += (from, to) => { previous = from; next = to; };

            _machine.ChangeState(_a);
            _machine.ChangeState(_b);

            Assert.AreSame(_a, previous);
            Assert.AreSame(_b, next);
        }

        [Test]
        public void Tick_ForwardsToTheCurrentState()
        {
            _machine.ChangeState(_a);
            _machine.Tick(0.016f);

            CollectionAssert.AreEqual(new[] { "A.Enter", "A.Tick" }, _log);
        }

        [Test]
        public void Tick_WithoutState_DoesNothing()
        {
            Assert.DoesNotThrow(() => _machine.Tick(0.016f));
        }
    }
}