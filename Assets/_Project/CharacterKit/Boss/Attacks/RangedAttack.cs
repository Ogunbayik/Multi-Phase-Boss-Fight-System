using CharacterKit.Core;
using UnityEngine;

namespace CharacterKit.Boss
{
    public class RangedAttack : IAttackStrategy
    {
        private readonly RangedAttackData _data;
        private readonly LayerMask _hitLayers;

        private float _elapsed;
        private float _nextAllowedTime;
        private bool _fired;

        public RangedAttack(RangedAttackData data, LayerMask hitLayers)
        {
            _data = data;
            _hitLayers = hitLayers;
        }

        public string Name => "Ranged";
        public BossAttackType Type => BossAttackType.Ranged;

        public bool CanUse(BossBase boss) => Time.time >= _nextAllowedTime;

        // Orta ve uzun mesafede en çok istenir.
        public float Score(BossBase boss)
        {
            return UtilityCurves.Trapezoid(boss.DistanceToTarget, _data.MinDistance,
                _data.IdealMinDistance, _data.IdealMaxDistance, _data.MaxDistance);
        }

        public void Begin(BossBase boss)
        {
            _elapsed = 0f;
            _fired = false;
            boss.RaiseTelegraph(_data.WindupTime);
            boss.RaiseAnimationFitted(_data.AnimationClip, _data.TotalTime);
        }

        public bool Tick(BossBase boss, float deltaTime)
        {
            _elapsed += deltaTime;
            boss.Motor.Move(Vector3.zero, deltaTime);

            if (_elapsed < _data.WindupTime)
            {
                // Hazırlıkta oyuncuyu takip eder, ateş anında baktığı yöne atar.
                boss.Motor.RotateTowards(boss.DirectionToTarget, deltaTime);
            }
            else if (!_fired)
            {
                Fire(boss);
                _fired = true;
            }

            return _elapsed >= _data.TotalTime;
        }

        public void End(BossBase boss)
        {
            _nextAllowedTime = Time.time + _data.Cooldown;
        }

        private void Fire(BossBase boss)
        {
            Vector3 forward = boss.transform.forward.Flat().normalized;
            int count = _data.ProjectileCount;

            for (int i = 0; i < count; i++)
            {
                // Mermiler, toplam açı boyunca eşit aralıkla dağılır.
                float t = count > 1 ? (float)i / (count - 1) - 0.5f : 0f;
                Vector3 direction = Quaternion.AngleAxis(t * _data.SpreadAngle, Vector3.up) * forward;

                boss.LeafLauncher.Fire(direction, _data.Damage, _data.ProjectileSpeed, _data.Lifetime, _hitLayers);
            }
        }
    }
}