using CharacterKit.Combat;
using CharacterKit.Core;
using UnityEngine;

namespace CharacterKit.Boss
{
    public class ChargeAttack : IAttackStrategy
    {
        private enum Stage { Roar, Run, Strike }

        private readonly ChargeAttackData _data;
        private readonly LayerMask _hitLayers;
        private readonly MeleeHitDetector _hitDetector = new MeleeHitDetector();

        private Stage _stage;
        private float _stageTime;
        private Vector3 _direction;
        private float _nextAllowedTime;

        public string Name => "Charge";
        public BossAttackType Type => BossAttackType.Charge;
        public ChargeAttack(ChargeAttackData data, LayerMask hitLayers)
        {
            _data = data;
            _hitLayers = hitLayers;
        }
        public bool CanUse(BossBase boss) => Time.time >= _nextAllowedTime;

        public float Score(BossBase boss)
        {
            float min = _data.MinDistance;
            float idealMin = Mathf.Min(min + 1.5f, _data.Reach);

            return UtilityCurves.Trapezoid(boss.DistanceToTarget, min, idealMin, _data.Reach, _data.MaxDistance);
        }
        public void Begin(BossBase boss)
        {
            _hitDetector.Reset();
            boss.RaiseTelegraph(_data.WindupTime);
            SetStage(Stage.Roar, boss);
        }
        public bool Tick(BossBase boss, float deltaTime)
        {
            _stageTime += deltaTime;

            switch (_stage)
            {
                case Stage.Roar:
                    TickRoar(boss, deltaTime);
                    return false;
                case Stage.Run:
                    TickRun(boss, deltaTime);
                    return false;
                default:
                    return TickStrike(boss, deltaTime);
            }
        }
        public void End(BossBase boss)
        {
            _nextAllowedTime = Time.time + _data.Cooldown;
        }
        private void TickRoar(BossBase boss, float deltaTime)
        {
            // Hazırlıkta oyuncuyu takip eder.
            boss.Motor.Move(Vector3.zero, deltaTime);
            boss.Motor.RotateTowards(boss.DirectionToTarget, deltaTime);

            if (_stageTime >= _data.WindupTime)
                SetStage(Stage.Run, boss);
        }
        private void TickRun(BossBase boss, float deltaTime)
        {
            boss.Motor.Move(_direction * _data.ChargeSpeed, deltaTime);

            bool reached = boss.DistanceToTarget <= _data.StrikeRange;
            if (reached || _stageTime >= _data.MaxRunDuration)
                SetStage(Stage.Strike, boss);
        }
        private bool TickStrike(BossBase boss, float deltaTime)
        {
            MeleeAttackData strike = _data.Strike;
            boss.Motor.Move(Vector3.zero, deltaTime);

            if (_stageTime < strike.ActiveStart)
                boss.Motor.RotateTowards(boss.DirectionToTarget, deltaTime);
            else if (_stageTime < strike.ActiveEnd)
                _hitDetector.Detect(boss.transform, strike, _hitLayers, boss.gameObject);

            return _stageTime >= strike.TotalTime;
        }
        private void SetStage(Stage stage, BossBase boss)
        {
            _stage = stage;
            _stageTime = 0f;

            switch (stage)
            {
                case Stage.Roar:
                    boss.RaiseAnimationFitted(_data.RoarClip, _data.WindupTime);
                    break;

                case Stage.Run:
                    // Atılma başlarken baktığı yön kilitlenir, oyuncu yana kaçabilir.
                    _direction = boss.transform.forward.Flat().normalized;
                    boss.RaiseAnimation(_data.RunClip, _data.RunAnimationSpeed);
                    break;

                case Stage.Strike:
                    boss.RaiseTelegraph(_data.Strike.ActiveStart);
                    boss.RaiseAnimationFitted(_data.Strike.AnimationClip, _data.Strike.TotalTime);
                    break;
            }
        }

    }
}