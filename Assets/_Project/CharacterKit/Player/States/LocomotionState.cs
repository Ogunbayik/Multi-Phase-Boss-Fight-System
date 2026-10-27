using UnityEngine;

namespace CharacterKit.Player
{
    public class LocomotionState : PlayerState
    {
        public LocomotionState(PlayerBase owner) : base(owner) { }

        public override void Tick(float deltaTime)
        {
            if (Owner.Dodge.CanEnter && Owner.InputReader.ConsumeDodge())
            {
                Owner.StateMachine.ChangeState(Owner.Dodge);
                return;
            }

            if (Owner.InputReader.ConsumeAttack())
            {
                Owner.StateMachine.ChangeState(Owner.Attack);
                return;
            }

            Vector3 direction = Owner.Motor.GetCameraRelativeDirection(Owner.InputReader.Move);

            Owner.Motor.RotateTowards(direction, deltaTime);
            Owner.Motor.Move(direction * Owner.Config.MoveSpeed, deltaTime);
        }
    }
}
