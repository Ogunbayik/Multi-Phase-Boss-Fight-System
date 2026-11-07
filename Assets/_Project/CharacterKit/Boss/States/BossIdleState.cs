using UnityEngine;

namespace CharacterKit.Boss
{
    public class BossIdleState : BossState
    {
        public BossIdleState(BossBase owner) : base(owner) { }

        public override void Tick(float deltaTime)
        {
            if (Owner.DistanceToTarget <= Owner.Config.DetectionRange)
            {
                Owner.StartAttackGap();
                Owner.StateMachine.ChangeState(Owner.Chase);
            }
        }
    }
}
