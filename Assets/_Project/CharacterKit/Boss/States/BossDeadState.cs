using UnityEngine;

namespace CharacterKit.Boss
{
    public class BossDeadState : BossState
    {
        public BossDeadState(BossBase owner) : base(owner) { }

        public override void Tick(float deltaTime)
        {
            Owner.Motor.Move(Vector3.zero, deltaTime);
        }
    }
}