using CharacterKit.Combat;
using CharacterKit.Core;
using UnityEngine;
using System.Collections.Generic;
using System;
using OB.Utils;

namespace CharacterKit.Boss
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(BossMotor))]
    [RequireComponent(typeof(Health))]
    public class BossBase : MonoBehaviour
    {
        public event Action<AnimationClip, float> OnAnimationRequested;
        public event Action<float> OnTelegraphStarted;
        public event Action<BossPhaseData> OnPhaseTransitionStarted;
        public event Action<int> OnPhaseTransitionFinished;

        [Header("Config References")]
        [SerializeField] private BossConfig _config;

        [Header("Transform References")]
        [SerializeField] private Transform _target;

        [Header("Encounter")]
        [Tooltip("Açıksa boss yerde yatarak başlar ve Wake() çağrılana kadar uyanmaz (intro için). Kapalıysa algılama menzilinde uyanır.")]
        [SerializeField] private bool _startDormant = true;


        [Header("Field References")]
        [SerializeField] private ExpandingField _field;

        public ExpandingField Field => _field;

        public BossBrain Brain { get; private set; }
        public BossConfig Config => _config;
        public Transform Target => _target;
        public BossMotor Motor { get; private set; }
        public Health Health { get; private set; }
        public StateMachine StateMachine { get; private set; }
        public LeafLauncher LeafLauncher { get; private set; }
        public AcornLauncher AcornLauncher { get; private set; }
        public BossShield Shield { get; private set; }


        public BossIdleState Idle { get; private set; }
        public BossChaseState Chase { get; private set; }
        public BossDeadState Dead { get; private set; }
        public BossAttackState Attack { get; private set; }
        public BossPhaseTransitionState PhaseTransition { get; private set; }
        public BossStandbyState Standby { get; private set; }
        public BossStrafeState Strafe { get; private set; }
        public BossDormantState Dormant { get; private set; }

        public BossPhaseData CurrentPhase { get; set; }
        public float SpeedMultiplier => CurrentPhase != null ? CurrentPhase.MoveSpeedMultiplier : 1f;
        public float DistanceToTarget =>
            _target != null ? (_target.position - transform.position).Flat().magnitude : float.PositiveInfinity;

        public Vector3 DirectionToTarget =>
            _target != null ? (_target.position - transform.position).Flat().normalized : transform.forward;

        public float NextAttackTime { get; private set; }
        public int PhaseIndex { get; set; }
        private Health _targetHealth;

        private void Awake()
        {
            Motor = GetComponent<BossMotor>();
            Health = GetComponent<Health>();
            LeafLauncher = GetComponent<LeafLauncher>();
            AcornLauncher = GetComponent<AcornLauncher>();
            Shield = GetComponentInChildren<BossShield>();

            Motor.Initialize(_config);
            
            StateMachine = new StateMachine();
            Idle = new BossIdleState(this);
            Chase = new BossChaseState(this);
            Dead = new BossDeadState(this);
            Attack = new BossAttackState(this);
            PhaseTransition = new BossPhaseTransitionState(this);
            Standby = new BossStandbyState(this);
            Strafe = new BossStrafeState(this);
            Dormant = new BossDormantState(this);

            var attacks = new List<IAttackStrategy>()
            {
                new SwingAttack(_config.SwingAttack, _config.HitLayers, _config.AttackCooldown,_config.StoppingDistance)
            };

            if (_config.ChargeAttack != null)
                attacks.Add(new ChargeAttack(_config.ChargeAttack, _config.HitLayers));

            if (_config.RangedAttack != null && LeafLauncher != null)
                attacks.Add(new RangedAttack(_config.RangedAttack, _config.HitLayers));

            if (_config.MeteorRain != null && AcornLauncher != null)
                attacks.Add(new AcornRainAttack(_config.MeteorRain, _config.HitLayers));

            if (_config.FieldAttack != null)
                attacks.Add(new BossFieldAttack(_config.FieldAttack, _config.HitLayers));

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

        private void Start() => StateMachine.Initialize(_startDormant ? Dormant : Idle);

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
        public void StartAttackGap()
        {
            NextAttackTime = Time.time + RandomUtils.GetRandomFloat(Config.AttackGapMin, Config.AttackGapMax);
        }
        public bool TryStartAttack()
        {
            if (Time.time < NextAttackTime) 
                return false;

            IAttackStrategy attack = Brain.Decide(this);
            if (attack == null) 
                return false;

            Attack.SetAttack(attack);
            StateMachine.ChangeState(Attack);
            return true;
        }
        public void RaiseAnimation(AnimationClip clip, float speed = 1f)
        {
            if (clip != null) 
                OnAnimationRequested?.Invoke(clip, speed);
        }
        public void RaiseAnimationFitted(AnimationClip clip, float duration)
        {
            if (clip != null) 
                OnAnimationRequested?.Invoke(clip, duration > 0f ? clip.length / duration : 1f);
        }
        public void RaisePhaseTransitionStarted(BossPhaseData phaseData) => OnPhaseTransitionStarted?.Invoke(phaseData);
        public void RaisePhaseTransitionFinished(int phaseIndex) => OnPhaseTransitionFinished?.Invoke(phaseIndex);
        public void ExitCutscene()
        {
            StateMachine.ChangeState(Chase);
        }
    }

}