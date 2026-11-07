using UnityEngine;
using CharacterKit.Core;

namespace CharacterKit.Boss
{
    public class BossChaseState : BossState
    {
        public BossChaseState(BossBase owner) : base(owner) { }

        public override void Enter()
        {
            base.Enter();
        }
        public override void Tick(float deltaTime)
        {
            if (Owner.TryStartAttack()) 
                return;

            Vector3 direction = Owner.DirectionToTarget;
            Owner.Motor.RotateTowards(direction, deltaTime);
            Owner.Motor.Move(direction * Owner.Config.MoveSpeed * Owner.SpeedMultiplier, deltaTime);

            if (Owner.DistanceToTarget <= Owner.Config.StrafeEnterDistance)
                Owner.StateMachine.ChangeState(Owner.Strafe);
        }
    }
}