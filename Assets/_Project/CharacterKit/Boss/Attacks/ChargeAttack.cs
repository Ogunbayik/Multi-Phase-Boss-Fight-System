using CharacterKit.Combat;
using CharacterKit.Core;
using UnityEngine;

namespace CharacterKit.Boss
{
    public class ChargeAttack : IAttackStrategy
    {
        public string Name => "Charge";

        public BossAttackType Type => BossAttackType.Charge;

        private readonly ChargeAttackData _data;
        private readonly LayerMask _hitLayers;
        private readonly MeleeHitDetector _hitDetector = new MeleeHitDetector();

        private Vector3 _direction;
        private bool _directionLocked;
        private float _elapsed;
        private float _nextAllowedTime;

        

        public ChargeAttack(ChargeAttackData data, LayerMask hitLayers)
        {
            _data = data;
            _hitLayers = hitLayers;
        }

        public bool CanUse(BossBase boss) => Time.time >= _nextAllowedTime;

        public void Begin(BossBase boss)
        {
            _elapsed = 0f;
            _directionLocked = false;
            _hitDetector.Reset();
            boss.RaiseTelegraph(_data.WindupTime);
        }

        public bool Tick(BossBase boss, float deltaTime)
        {
            _elapsed += deltaTime;

            if (_elapsed < _data.WindupTime)
            {
                // Hazırlıkta oyuncuyu takip eder.
                boss.Motor.Move(Vector3.zero, deltaTime);
                boss.Motor.RotateTowards(boss.DirectionToTarget, deltaTime);
            }
            else if (_elapsed < _data.ChargeEndTime)
            {
                // Atılma başlarken baktığı yön kilitlenir, oyuncu yana kaçabilir.
                if (!_directionLocked)
                {
                    _direction = boss.transform.forward.Flat().normalized;
                    _directionLocked = true;
                }

                boss.Motor.Move(_direction * _data.ChargeSpeed, deltaTime);

                Vector3 position = boss.transform.position;
                _hitDetector.Detect(position, position, _data.HitRadius, _data.Damage, _hitLayers, boss.gameObject);
            }
            else
            {
                boss.Motor.Move(Vector3.zero, deltaTime);
            }

            return _elapsed >= _data.TotalTime;
        }

        public void End(BossBase boss)
        {
            _nextAllowedTime = Time.time + _data.Cooldown;
        }

        public float Score(BossBase boss)
        {
            float min = _data.MinDistance;
            float idealMin = Mathf.Min(min + 1.5f, _data.Reach);

            return UtilityCurves.Trapezoid(boss.DistanceToTarget, min, idealMin, _data.Reach, _data.MaxDistance);
        }
    }
}