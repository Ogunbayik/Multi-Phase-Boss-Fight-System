using UnityEngine;

namespace CharacterKit.Boss
{
    public class BossChaseState : BossState
    {
        public BossChaseState(BossBase owner) : base(owner) { }

        public override void Tick(float deltaTime)
        {
            Vector3 direction = Owner.DirectionToTarget;
            Owner.Motor.RotateTowards(direction, deltaTime);

            // Durma mesafesine gelince yürümeyi bırakır ama oyuncuya bakmaya devam eder.
            bool inRange = Owner.DistanceToTarget <= Owner.Config.StoppingDistance;

            if (inRange && Owner.Attack.CanEnter)
            {
                Owner.StateMachine.ChangeState(Owner.Attack);
                return;
            }

            Vector3 velocity = inRange ? Vector3.zero : direction * Owner.Config.MoveSpeed;

            Owner.Motor.Move(velocity, deltaTime);
        }
    }
}