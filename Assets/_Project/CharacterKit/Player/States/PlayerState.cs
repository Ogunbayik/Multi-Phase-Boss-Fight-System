using CharacterKit.Core;
using UnityEngine;

namespace CharacterKit.Player
{
    public abstract class PlayerState : IState
    {
        protected readonly PlayerBase Owner;

        protected PlayerState(PlayerBase owner)
        {
            Owner = owner;
        }

        public virtual void Enter() { }
        public virtual void Tick(float deltaTime) { }
        public virtual void Exit() { }
    }
}
