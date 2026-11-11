using CharacterKit.Combat;
using UnityEngine;

namespace CharacterKit.Boss
{
    public class SwingAttack : IAttackStrategy
    {
        public string Name => "Swing";
        public BossAttackType Type => BossAttackType.Swing;

        private readonly MeleeAttackData _data;
        private readonly LayerMask _hitLayers;
        private readonly float _cooldown;
        private readonly float _maxDistance;
        private readonly MeleeHitDetector _hitDetector = new MeleeHitDetector();

        private float _elapsed;
        private float _nextAllowedTime;

        public SwingAttack(MeleeAttackData data, LayerMask hitLayers, float cooldown, float maxDistance)
        {
            _data = data;
            _hitLayers = hitLayers;
            _cooldown = cooldown;
            _maxDistance = maxDistance;
        }

        public bool CanUse(BossBase boss) => Time.time >= _nextAllowedTime;

        public void Begin(BossBase boss)
        {
            _elapsed = 0f;
            _hitDetector.Reset();
            boss.RaiseTelegraph(_data.ActiveStart);
            boss.RaiseAnimationFitted(_data.AnimationClip, _data.TotalTime);
        }

        public bool Tick(BossBase boss, float deltaTime)
        {
            _elapsed += deltaTime;

            // Yatay hareket yok, yerçekimi çalışmaya devam eder.
            boss.Motor.Move(Vector3.zero, deltaTime);

            if (_elapsed < _data.ActiveStart)
            {
                // Hazırlıkta oyuncuyu takip eder, vuruş başlayınca yönü kilitlenir.
                boss.Motor.RotateTowards(boss.DirectionToTarget, deltaTime);
            }
            else if (_elapsed < _data.ActiveEnd)
            {
                _hitDetector.Detect(boss.transform, _data, _hitLayers, boss.gameObject);
            }

            return _elapsed >= _data.TotalTime;
        }
        public void End(BossBase boss)
        {
            _nextAllowedTime = Time.time + _cooldown;
        }
        public float Score(BossBase boss)
        {
            return UtilityCurves.Trapezoid(boss.DistanceToTarget, 0f, 0f, _maxDistance, _maxDistance + 1.5f);
        }
    }
}