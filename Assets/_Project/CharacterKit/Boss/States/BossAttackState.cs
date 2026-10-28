using CharacterKit.Combat;
using UnityEngine;

namespace CharacterKit.Boss
{
    public class BossAttackState : BossState
    {
        private readonly MeleeHitDetector _hitDetector = new MeleeHitDetector();
        private float _elapsed;
        private float _nextAllowedTime;

        public BossAttackState(BossBase owner) : base(owner) { }

        public bool CanEnter => Time.time >= _nextAllowedTime;

        public override void Enter()
        {
            Debug.Log("BossAttack: Enter");
            _elapsed = 0f;
            _hitDetector.Reset();
            Owner.RaiseTelegraph(Owner.Config.SwingAttack.ActiveStart);
        }

        public override void Tick(float deltaTime)
        {
            _elapsed += deltaTime;
            MeleeAttackData data = Owner.Config.SwingAttack;

            // Yatay hareket yok, yerçekimi çalışmaya devam eder.
            Owner.Motor.Move(Vector3.zero, deltaTime);

            if (_elapsed < data.ActiveStart)
            {
                // Hazırlıkta oyuncuyu takip eder, vuruş başlayınca yönü kilitlenir.
                Owner.Motor.RotateTowards(Owner.DirectionToTarget, deltaTime);
            }
            else if (_elapsed < data.ActiveEnd)
            {
                int hits = _hitDetector.Detect(Owner.transform, data, Owner.Config.HitLayers, Owner.gameObject);
                if (hits > 0) Debug.Log($"BossAttack: hit {hits}");
                //_hitDetector.Detect(Owner.transform, data, Owner.Config.HitLayers, Owner.gameObject);
            }

            if (_elapsed >= data.TotalTime)
                Owner.StateMachine.ChangeState(Owner.Chase);
        }

        public override void Exit()
        {
            _nextAllowedTime = Time.time + Owner.Config.AttackCooldown;
        }
    }
}
