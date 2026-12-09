using UnityEngine;

namespace CharacterKit.Boss
{
    public class AcornRainAttack : IAttackStrategy
    {
        private enum Stage { Windup, Rain, Recovery }

        private readonly MeteorRainData _data;
        private readonly LayerMask _hitLayers;

        private Stage _stage;
        private float _elapsed;
        private float _spawnTimer;
        private float _nextAllowedTime;

        public AcornRainAttack(MeteorRainData data, LayerMask hitLayers)
        {
            _data = data;
            _hitLayers = hitLayers;
        }

        public string Name => "AcornRain";
        public BossAttackType Type => BossAttackType.AcornRain;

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
            SetStage(Stage.Windup, boss);
        }

        public bool Tick(BossBase boss, float deltaTime)
        {
            _elapsed += deltaTime;
            boss.Motor.Move(Vector3.zero, deltaTime);

            switch (_stage)
            {
                case Stage.Windup:
                    boss.Motor.RotateTowards(boss.DirectionToTarget, deltaTime);

                    if (_elapsed >= _data.WindupTime)
                        SetStage(Stage.Rain, boss);
                    break;

                case Stage.Rain:
                    _spawnTimer -= deltaTime;

                    if (_spawnTimer <= 0f)
                    {
                        SpawnMeteor(boss);
                        _spawnTimer += _data.Interval;
                    }

                    if (_elapsed >= _data.RainEndTime)
                        SetStage(Stage.Recovery, boss);
                    break;
            }

            return _elapsed >= _data.TotalTime;
        }

        // Saldırı yarıda kesilse bile (ölüm, faz geçişi) kalkan temizlenir.
        public void End(BossBase boss)
        {
            SetShield(boss, false);
            _nextAllowedTime = Time.time + _data.Cooldown;
        }
        private void SetStage(Stage stage, BossBase boss)
        {
            _stage = stage;

            switch (stage)
            {
                case Stage.Windup:
                    boss.RaiseAnimationFitted(_data.WindupClip, _data.WindupTime);
                    break;

                case Stage.Rain:
                    boss.RaiseAnimation(_data.RainClip);
                    break;

                case Stage.Recovery:
                    // Yağmur bitti: kalkan iner, boss toparlanma süresi boyunca savunmasız.
                    SetShield(boss, false);
                    boss.RaiseAnimationFitted(_data.RecoveryClip, _data.RecoveryTime);
                    break;
            }
        }
        private void SpawnMeteor(BossBase boss)
        {
            Vector2 offset = Random.insideUnitCircle * _data.AimRadius;
            Vector3 target = boss.Target.position;
            Vector3 impact = new Vector3(target.x + offset.x, boss.Motor.FootY, target.z + offset.y);

            boss.AcornLauncher.Spawn(impact, _data.FallDelay, _data.ImpactRadius, _data.Damage, _hitLayers);
        }

        private void SetShield(BossBase boss, bool up)
        {
            boss.Health.IsInvulnerable = up;

            if (boss.Shield != null) 
                boss.Shield.SetActive(up);
        }
    }
}