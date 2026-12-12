using System;
using UnityEngine;


namespace CharacterKit.Contracts
{
    public enum GameplayState
    {
        Intro,
        Exploration,
        Combat
    }
    public class GameplayStateController : MonoBehaviour
    {
        public event Action<GameplayState> OnStateChanged;
        public GameplayState CurrentState { get; private set; } = GameplayState.Exploration;

        public void SetState(GameplayState nextState)
        {
            if (CurrentState == nextState)
                return;

            CurrentState = nextState;
            OnStateChanged?.Invoke(CurrentState);
        }
    }
}
