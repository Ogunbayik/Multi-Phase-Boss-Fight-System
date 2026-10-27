using CharacterKit.Combat;
using UnityEngine;

namespace CharacterKit.Player
{
    public class AttackState : PlayerState
    {
        private readonly MeleeHitDetector _hitDetector = new MeleeHitDetector();
        private MeleeAttackData _current;
        private int _comboIndex;
        private float _elapsed;

        public AttackState(PlayerBase owner) : base(owner) { }

        public override void Enter() => StartAttack(0);

        public override void Tick(float deltaTime)
        {
            _elapsed += deltaTime;

            Owner.Motor.Move(Vector3.zero, deltaTime);

            if (_elapsed >= _current.ActiveStart && _elapsed < _current.ActiveEnd)
            {
                int hits = _hitDetector.Detect(Owner.transform, _current, Owner.Config.HitLayers, Owner.gameObject);

                if (hits > 0)
                    Owner.HitStop.Trigger(_current.HitStopDuration);
            }
            else if (_elapsed >= _current.ActiveEnd)
            {

                if (Owner.Dodge.CanEnter && Owner.InputReader.ConsumeDodge())
                {
                    Owner.StateMachine.ChangeState(Owner.Dodge);
                    return;
                }

                if (TryContinueCombo()) 
                    return;
            }

            if (_elapsed >= _current.TotalTime)
                Owner.StateMachine.ChangeState(Owner.Locomotion);
        }

        private bool TryContinueCombo()
        {
            int next = _comboIndex + 1;

            if (next >= Owner.Config.LightCombo.Length) 
                return false;

            if (!Owner.InputReader.ConsumeAttack()) 
                return false;

            StartAttack(next);
            return true;
        }

        private void StartAttack(int index)
        {
            _comboIndex = index;
            _current = Owner.Config.LightCombo[index];
            _elapsed = 0f;
            _hitDetector.Reset();

            Vector3 input = Owner.Motor.GetCameraRelativeDirection(Owner.InputReader.Move);
            if (input.sqrMagnitude > 0.001f)
                Owner.Motor.SnapRotation(input);
        }
    }
}
