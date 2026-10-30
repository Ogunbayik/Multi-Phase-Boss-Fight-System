using UnityEngine;

namespace CharacterKit.Boss
{
    public class MeteorRainAttack : IAttackStrategy
    {
        private readonly MeteorRainData _data;
        private readonly LayerMask _hitLayers;

        private float _elapsed;
        private float _spawnTimer;
        private float _nextAllowedTime;
        private bool _shieldUp;

        public MeteorRainAttack(MeteorRainData data, LayerMask hitLayers)
        {
            _data = data;
            _hitLayers = hitLayers;
        }

        public string Name => "Meteor";
        public BossAttackType Type => BossAttackType.MeteorRain;

        public bool CanUse(BossBase boss) => Time.time >= _nextAllowedTime;

        // Oyuncu yakındayken daha çok istenir, uzaklaştıkça düşer.
        public float Score(BossBase boss)
        {
            return UtilityCurves.Trapezoid(boss.DistanceToTarget, 0f, 0f, _data.IdealDistance, _data.MaxDistance);
        }

        public void Begin(BossBase boss)
        {
            _elapsed = 0f;
            _spawnTimer = 0f;

            SetShield(boss, true);
            boss.RaiseTelegraph(_data.WindupTime);
        }

        public bool Tick(BossBase boss, float deltaTime)
        {
            _elapsed += deltaTime;
            boss.Motor.Move(Vector3.zero, deltaTime);

            if (_elapsed < _data.WindupTime)
            {
                boss.Motor.RotateTowards(boss.DirectionToTarget, deltaTime);
            }
            else if (_elapsed < _data.RainEndTime)
            {
                _spawnTimer -= deltaTime;

                if (_spawnTimer <= 0f)
                {
                    SpawnMeteor(boss);
                    _spawnTimer += _data.Interval;
                }
            }
            else if (_shieldUp)
            {
                // Yağmur bitti: kalkan iner, boss toparlanma süresi boyunca savunmasız.
                SetShield(boss, false);
            }

            return _elapsed >= _data.TotalTime;
        }

        // Saldırı yarıda kesilse bile (ölüm, faz geçişi) kalkan temizlenir.
        public void End(BossBase boss)
        {
            SetShield(boss, false);
            _nextAllowedTime = Time.time + _data.Cooldown;
        }

        private void SpawnMeteor(BossBase boss)
        {
            Vector2 offset = Random.insideUnitCircle * _data.AimRadius;
            Vector3 target = boss.Target.position;
            Vector3 impact = new Vector3(target.x + offset.x, boss.Motor.FootY, target.z + offset.y);

            boss.Meteors.Spawn(impact, _data.FallDelay, _data.ImpactRadius, _data.Damage, _hitLayers);
        }

        private void SetShield(BossBase boss, bool up)
        {
            _shieldUp = up;
            boss.Health.IsInvulnerable = up;

            if (boss.Shield != null) boss.Shield.SetActive(up);
        }
    }
}