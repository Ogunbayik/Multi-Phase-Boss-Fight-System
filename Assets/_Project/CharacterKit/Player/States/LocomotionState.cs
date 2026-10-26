using UnityEngine;

namespace CharacterKit.Player
{
    public class LocomotionState : PlayerState
    {
        public LocomotionState(PlayerBase owner) : base(owner) { }

        public override void Tick(float deltaTime)
        {
            Vector3 direction = Owner.Motor.GetCameraRelativeDirection(Owner.InputReader.Move);

            Owner.Motor.RotateTowards(direction, deltaTime);
            Owner.Motor.Move(direction * Owner.Config.MoveSpeed, deltaTime);
        }
    }
}
