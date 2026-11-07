using UnityEngine;
using OB.Utils;

namespace CharacterKit.Boss
{
    public class BossStrafeState : BossState
    {
        // Chase ile Strafe arasında gidip gelmeyi önler.
        private const float LeaveHysteresis = 1.5f;

        private float _radius;
        private float _direction = 1f;
        private float _switchTimer;

        public BossStrafeState(BossBase owner) : base(owner) { }

        public override void Enter()
        {
            BossConfig config = Owner.Config;
            _radius = Mathf.Clamp(Owner.DistanceToTarget, config.StoppingDistance, config.StrafeEnterDistance);
            _direction = Random.value < 0.5f ? -1f : 1f;
            ResetSwitchTimer();
        }

        public override void Tick(float deltaTime)
        {
            BossConfig config = Owner.Config;

            if (Owner.TryStartAttack()) 
                return;

            float distance = Owner.DistanceToTarget;

            if (distance > config.StrafeEnterDistance + LeaveHysteresis)
            {
                Owner.StateMachine.ChangeState(Owner.Chase);
                return;
            }

            if (Time.time >= Owner.NextAttackTime)
                _radius = Mathf.MoveTowards(_radius, config.StoppingDistance, config.CloseInSpeed * deltaTime);

            _switchTimer -= deltaTime;
            if (_switchTimer <= 0f)
            {
                _direction = -_direction;
                ResetSwitchTimer();
            }

            Vector3 toTarget = Owner.DirectionToTarget;
            Owner.Motor.RotateTowards(toTarget, deltaTime);

            Vector3 tangent = Vector3.Cross(Vector3.up, toTarget) * _direction;
            float radial = Mathf.Clamp(distance - _radius, -1f, 1f);
            Vector3 move = Vector3.ClampMagnitude(tangent + toTarget * radial * 0.5f, 1f);

            float speed = config.MoveSpeed * config.StrafeSpeedMultiplier * Owner.SpeedMultiplier;
            Owner.Motor.Move(move * speed, deltaTime);
        }

        private void ResetSwitchTimer()
        {
            _switchTimer = RandomUtils.GetRandomFloat(Owner.Config.StrafeSwitchMin, Owner.Config.StrafeSwitchMax);
        }
    }
}
