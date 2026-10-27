using CharacterKit.Core;
using UnityEngine;

namespace CharacterKit.Player
{
    public class DodgeState : PlayerState
    {
        private Vector3 _direction;
        private float _elapsed;
        private float _nextAllowedTime;

        public DodgeState(PlayerBase owner) : base(owner) { }

        public bool CanEnter => Time.time >= _nextAllowedTime;

        public override void Enter()
        {
            Vector3 input = Owner.Motor.GetCameraRelativeDirection(Owner.InputReader.Move);
            _direction = input.sqrMagnitude > 0.001f ? input.normalized : Owner.transform.forward.Flat();

            Owner.Motor.SnapRotation(_direction);
            Owner.Health.IsInvulnerable = true;
            _elapsed = 0f;
        }
        public override void Tick(float deltaTime)
        {
            _elapsed += deltaTime;

            if (_elapsed >= Owner.Config.DodgeInvulnerableTime)
                Owner.Health.IsInvulnerable = false;

            Owner.Motor.Move(_direction * Owner.Config.DodgeSpeed, deltaTime);

            if (_elapsed >= Owner.Config.DodgeDuration)
                Owner.StateMachine.ChangeState(Owner.Locomotion);

            Debug.Log($"i-frame: {Owner.Health.IsInvulnerable}");
        }
        public override void Exit()
        {
            Owner.Health.IsInvulnerable = false;
            _nextAllowedTime = Time.time + Owner.Config.DodgeCooldown;
        }
    }
}
