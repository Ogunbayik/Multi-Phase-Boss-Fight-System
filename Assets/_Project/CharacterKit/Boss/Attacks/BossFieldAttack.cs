using Cysharp.Threading.Tasks;
using UnityEngine;

namespace CharacterKit.Boss
{
    public class BossFieldAttack : IAttackStrategy
    {
        private readonly FieldAttackData _data;
        private readonly LayerMask _hitLayers;


        private float _elapsed;
        private float _nextAllowedTime;
        private bool _fieldStarted;
        private bool _finished;
        public string Name => "Field";
        public BossAttackType Type => BossAttackType.FieldAttack;
        public BossFieldAttack(FieldAttackData data, LayerMask hitLayers)
        {
            _data = data;
            _hitLayers = hitLayers;
        }
        public bool CanUse(BossBase boss) => Time.time >= _nextAllowedTime;
        public float Score(BossBase boss)
        {
            return UtilityCurves.Trapezoid(boss.DistanceToTarget, 0f, 0f, _data.MaxDistance, _data.MaxDistance + 1.5f);
        }

        public void Begin(BossBase boss)
        {
            _elapsed = 0f;
            _fieldStarted = false;
            _finished = false;

            boss.RaiseAnimationFitted(_data.AnimationClip, _data.TotalTime);
        }
        public bool Tick(BossBase boss, float deltaTime)
        {
            _elapsed += deltaTime;

            // Yatay hareket yok, yerçekimi çalışmaya devam eder.
            boss.Motor.Move(Vector3.zero, deltaTime);

            if (!_fieldStarted && _elapsed >= _data.FieldStartTime)
            {
                _fieldStarted = true;
                StartField(boss);
            }

            if (_elapsed < _data.TotalTime) return false;

            _finished = true;
            return true;
        }
        public void End(BossBase boss)
        {
            _nextAllowedTime = Time.time + _data.Cooldown;

            // Normal bitişte alan kendi süresiyle büyümeye devam eder.
            // Yarıda kesildiyse (ölüm, faz geçişi) alanı kapat.
            if (_fieldStarted && !_finished)
                boss.Field.End().Forget();
        }

        private void StartField(BossBase boss)
        {
            Vector3 center = new Vector3(boss.transform.position.x, boss.Motor.FootY, boss.transform.position.z);

            boss.Field.Begin(center, boss.gameObject, _hitLayers,
                _data.FieldRadius, _data.FieldDuration, _data.FieldDamagePerTick, _data.FieldTickInterval);
        }
    }
}
