using CharacterKit.Core;
using CharacterKit.Boss;
using UnityEngine;

namespace CharacterKit.Visuals
{
    [DefaultExecutionOrder(100)]
    public class BossAnimationBridge : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private float _crossFadeDuration = 0.15f;
        [SerializeField] private float _speedDamp = 0.1f;

        private BossBase _boss;
        private Animator _animator;
        private CharacterController _controller;
        private int _currentHash;

        private void Awake()
        {
            if (_boss == null) 
                _boss = GetComponentInParent<BossBase>();

            if (_animator == null) 
                _animator = GetComponent<Animator>();

            _controller = _boss.GetComponent<CharacterController>();
            _animator.applyRootMotion = false;
        }

        private void OnEnable()
        {
            _boss.StateMachine.OnStateChanged += HandleStateChanged;
            _boss.OnAnimationRequested += HandleAnimationRequested;
            _boss.OnPhaseTransitionStarted += OnPhaseTransitionStarted;
        }
        private void OnDisable()
        {
            _boss.StateMachine.OnStateChanged -= HandleStateChanged;
            _boss.OnAnimationRequested -= HandleAnimationRequested;
            _boss.OnPhaseTransitionStarted -= OnPhaseTransitionStarted;
        }

        private void Update()
        {
            Vector3 local = _boss.transform.InverseTransformDirection(_controller.velocity.Flat());
            _animator.SetFloat(BossAnimations.MoveX, local.x, _speedDamp, Time.deltaTime);
            _animator.SetFloat(BossAnimations.MoveZ, local.z, _speedDamp, Time.deltaTime);
        }
        private void HandleAnimationRequested(AnimationClip clip, float speed)
        {
            _animator.SetFloat(BossAnimations.AttackSpeed, speed);
            Play(Animator.StringToHash(clip.name));
        }
        private void HandleStateChanged(IState previous, IState next)
        {
            if (next == _boss.Dormant)
                PlayState(BossAnimations.LieDown);
            else if (next == _boss.Dead)
                PlayState(BossAnimations.Death);
            else if (next == _boss.Chase || next == _boss.Strafe)
                PlayState(BossAnimations.Locomotion);
            else if (next == _boss.PhaseTransition)
                PlayState(BossAnimations.PhaseTransition);
            else if (next == _boss.Idle || next == _boss.Standby)
                PlayState(BossAnimations.Idle);
        }
        private void OnPhaseTransitionStarted(BossPhaseData data)
        {
            Debug.Log("Phase Index: " + data.PhaseIndex);
            Play(BossAnimations.PowerUp);
        }
        private void PlayState(int hash)
        {
            if (hash != _currentHash) 
                Play(hash);
        }
        private void Play(int hash)
        {
            _currentHash = hash;
            _animator.CrossFadeInFixedTime(hash, _crossFadeDuration);
        }
    }
}
