using CharacterKit.Combat;
using UnityEngine;

namespace CharacterKit.Player
{
    public class AttackState : PlayerState
    {
        private readonly MeleeHitDetector _hitDetector = new MeleeHitDetector();
        private float _elapsed;

        public AttackState(PlayerBase owner) : base(owner) { }

        public override void Enter()
        {
            _elapsed = 0f;
            _hitDetector.Reset();

            Vector3 input = Owner.Motor.GetCameraRelativeDirection(Owner.InputReader.Move);
            if (input.sqrMagnitude > 0.001f)
                Owner.Motor.SnapRotation(input);
        }

        public override void Tick(float deltaTime)
        {
            _elapsed += deltaTime;

            Owner.Motor.Move(Vector3.zero, deltaTime);

            MeleeAttackData data = Owner.Config.LightAttack;

            if (_elapsed >= data.ActiveStart && _elapsed < data.ActiveEnd)
            {
                _hitDetector.Detect(Owner.transform, data, Owner.Config.HitLayers, Owner.gameObject);
            }
            else if (_elapsed >= data.ActiveEnd && Owner.Dodge.CanEnter && Owner.InputReader.ConsumeDodge())
            {
                Owner.StateMachine.ChangeState(Owner.Dodge);
                return;
            }

            if (_elapsed >= data.TotalTime)
                Owner.StateMachine.ChangeState(Owner.Locomotion);
        }
    }
}
