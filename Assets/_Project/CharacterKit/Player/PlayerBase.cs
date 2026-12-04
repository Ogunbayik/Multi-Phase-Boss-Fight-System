using CharacterKit.Combat;
using CharacterKit.Core;
using System;
using UnityEngine;

namespace CharacterKit.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputReader))]
    [RequireComponent(typeof(PlayerMotor))]
    [RequireComponent(typeof(Health))]
    public class PlayerBase : MonoBehaviour
    {
        public event Action<MeleeAttackData> OnAttackStarted;
        public event Action OnCutsceneStarted;

        [Header("Player References")]
        [SerializeField] private PlayerConfig _config;

        [Header("Transform References")]
        [SerializeField] private Transform _cameraTransform;



        public PlayerConfig Config => _config;
        public PlayerInputReader InputReader { get; private set; }
        public PlayerMotor Motor { get; private set; }
        public Health Health { get; private set; }
        public HitStopController HitStop { get; private set; }

        public StateMachine StateMachine { get; private set; }
        public LocomotionState Locomotion { get; private set; }
        public DodgeState Dodge { get; private set; }
        public DeadState Dead { get; private set; }
        public AttackState Attack { get; private set; }
        public CutsceneState Cutscene { get; private set; }

        private void Awake()
        {
            InputReader = GetComponent<PlayerInputReader>();
            Motor = GetComponent<PlayerMotor>();
            Health = GetComponent<Health>();
            HitStop = GetComponentInChildren<HitStopController>();

            if (_cameraTransform == null && Camera.main != null)
                _cameraTransform = Camera.main.transform;

            Motor.Initialize(_config, _cameraTransform);

            StateMachine = new StateMachine();
            Locomotion = new LocomotionState(this);
            Dodge = new DodgeState(this);
            Dead = new DeadState(this);
            Attack = new AttackState(this);
            Cutscene = new CutsceneState(this);
        }
        private void Start() => StateMachine.Initialize(Locomotion);
        private void OnEnable() => Health.OnDied += HandleDied;
        private void OnDisable() =>  Health.OnDied -= HandleDied;
        private void Update()
        {
            StateMachine.Tick(Time.deltaTime);
        }
        private void HandleDied() => StateMachine.ChangeState(Dead);
        public void RaiseAttackStarted(MeleeAttackData data) => OnAttackStarted?.Invoke(data);
        private void OnDrawGizmosSelected()
        {
            if (_config == null || _config.LightCombo == null) return;

            Gizmos.color = Color.red;
            foreach (MeleeAttackData attack in _config.LightCombo)
            {
                if (attack == null) continue;
                Gizmos.DrawWireSphere(attack.GetHitCenter(transform), attack.Radius);
            }
        }
        public void EnterCutscene()
        {
            StateMachine.ChangeState(Cutscene);
            OnCutsceneStarted?.Invoke();
        }
        public void ExitCutscene()
        {
            if (Health.IsDead)
                return;

            StateMachine.ChangeState(Locomotion);
        }
    }
}