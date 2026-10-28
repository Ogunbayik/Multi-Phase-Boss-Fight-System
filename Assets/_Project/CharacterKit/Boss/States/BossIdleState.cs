using UnityEngine;

namespace CharacterKit.Boss
{
    public class BossIdleState : BossState
    {
        public BossIdleState(BossBase owner) : base(owner) { }

        public override void Tick(float deltaTime)
        {
            Owner.Motor.Move(UnityEngine.Vector3.zero, deltaTime);

            if (Owner.DistanceToTarget <= Owner.Config.DetectionRange)
                Owner.StateMachine.ChangeState(Owner.Chase);
        }
    }
}
