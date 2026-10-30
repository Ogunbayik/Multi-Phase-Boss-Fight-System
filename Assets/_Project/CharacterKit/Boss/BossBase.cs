using CharacterKit.Combat;
using CharacterKit.Core;
using UnityEngine;
using System.Collections.Generic;
using System;

namespace CharacterKit.Boss
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(BossMotor))]
    [RequireComponent(typeof(Health))]
    public class BossBase : MonoBehaviour
    {
        public event Action<float> OnTelegraphStarted;


        [Header("Boss References")]
        [SerializeField] private BossConfig _config;

        [Header("Transform References")]
        [SerializeField] private Transform _target;

        public BossBrain Brain { get; private set; }
        public BossConfig Config => _config;
        public Transform Target => _target;
        public BossMotor Motor { get; private set; }
        public Health Health { get; private set; }
        public StateMachine StateMachine { get; private set; }
        public ProjectileLauncher Launcher { get; private set; }
        public MeteorLauncher Meteors { get; private set; }
        public BossShield Shield { get; private set; }

        public BossIdleState Idle { get; private set; }
        public BossChaseState Chase { get; private set; }
        public BossDeadState Dead { get; private set; }
        public BossAttackState Attack { get; private set; }
        public BossPhaseTransitionState PhaseTransition { get; private set; }
        public BossStandbyState Standby { get; private set; }

        public BossPhaseData CurrentPhase { get; set; }
        public float SpeedMultiplier => CurrentPhase != null ? CurrentPhase.MoveSpeedMultiplier : 1f;
        public float DistanceToTarget =>
            _target != null ? (_target.position - transform.position).Flat().magnitude : float.PositiveInfinity;

        public Vector3 DirectionToTarget =>
            _target != null ? (_target.position - transform.position).Flat().normalized : transform.forward;


        private Health _targetHealth;

        private void Awake()
        {
            Motor = GetComponent<BossMotor>();
            Health = GetComponent<Health>();
            Launcher = GetComponent<ProjectileLauncher>();
            Meteors = GetComponent<MeteorLauncher>();
            Shield = GetComponentInChildren<BossShield>();

            Motor.Initialize(_config);

            
            StateMachine = new StateMachine();
            Idle = new BossIdleState(this);
            Chase = new BossChaseState(this);
            Dead = new BossDeadState(this);
            Attack = new BossAttackState(this);
            PhaseTransition = new BossPhaseTransitionState(this);
            Standby = new BossStandbyState(this);

            var attacks = new List<IAttackStrategy>()
            {
                new SwingAttack(_config.SwingAttack, _config.HitLayers, _config.AttackCooldown,_config.StoppingDistance)
            };

            if (_config.ChargeAttack != null)
                attacks.Add(new ChargeAttack(_config.ChargeAttack, _config.HitLayers));

            if (_config.RangedAttack != null && Launcher != null)
                attacks.Add(new RangedAttack(_config.RangedAttack, _config.HitLayers));

            if (_config.MeteorRain != null && Meteors != null)
                attacks.Add(new MeteorRainAttack(_config.MeteorRain, _config.HitLayers));

            Brain = new BossBrain(attacks, _config.MinAttackScore, _config.RepeatPenalty);

            _targetHealth = _target != null ? _target.GetComponentInParent<Health>() : null;
        }

        private void OnEnable()
        {
            Health.OnDied += HandleDied;

            if (_targetHealth != null) 
                _targetHealth.OnDied += HandleTargetDied;
        }
        private void OnDisable()
        {
            Health.OnDied -= HandleDied;

            if (_targetHealth != null)
                _targetHealth.OnDied -= HandleTargetDied;
        }

        private void Start() => StateMachine.Initialize(Idle);

        private void Update()
        {
            StateMachine.Tick(Time.deltaTime);
        }
        private void HandleDied() => StateMachine.ChangeState(Dead);
        private void HandleTargetDied()
        {
            if (Health.IsDead) 
                return;

            StateMachine.ChangeState(Standby);
        }
        private void OnDrawGizmosSelected()
        {
            if (_config == null) 
                return;

            if (_config.SwingAttack != null)
            {
                Gizmos.color = new Color(1f, 0.5f, 0f);
                Gizmos.DrawWireSphere(_config.SwingAttack.GetHitCenter(transform), _config.SwingAttack.Radius);
            }

            if (_config.ChargeAttack != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(transform.position, _config.ChargeAttack.MinDistance);
                Gizmos.DrawWireSphere(transform.position, _config.ChargeAttack.MaxDistance);
            }

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _config.DetectionRange);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _config.StoppingDistance);
        }
        public void RaiseTelegraph(float duration) => OnTelegraphStarted?.Invoke(duration);
    }
}