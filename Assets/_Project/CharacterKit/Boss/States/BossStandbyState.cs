using UnityEngine;

namespace CharacterKit.Boss
{
    public class BossStandbyState : BossState
    {
        public BossStandbyState(BossBase owner) : base(owner) { }

        public override void Tick(float deltaTime)
        {
            Owner.Motor.Move(Vector3.zero, deltaTime);
        }
    }
}