using CharacterKit.Core;
using UnityEngine;

namespace CharacterKit.Boss
{
    public abstract class BossState : IState
    {
        protected readonly BossBase Owner;
        protected BossState(BossBase owner)
        {
            Owner = owner;
        }
        public virtual void Enter() { }
        public virtual void Tick(float deltaTime) { }
        public virtual void Exit() { }
    }
}
