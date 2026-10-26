using System;

namespace CharacterKit.Core
{
    public class StateMachine
    {
        public IState CurrentState { get; private set; }
        public IState PreviousState { get; private set; }

        public event Action<IState, IState> OnStateChanged;

        public void Initialize(IState initialState)
        {
            if (CurrentState != null)
                return;

            CurrentState = initialState;
            ChangeState(initialState);
        }
        public void ChangeState(IState nextState)
        {
            if (nextState == null || nextState == CurrentState) 
                return;

            CurrentState?.Exit();
            PreviousState = CurrentState;
            CurrentState = nextState;
            CurrentState.Enter();

            OnStateChanged?.Invoke(PreviousState, CurrentState);
        }
        public void Tick(float deltaTime)
        {
            CurrentState?.Tick(deltaTime);
        }
    }
}