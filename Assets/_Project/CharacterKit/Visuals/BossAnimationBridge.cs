using CharacterKit.Core;
using CharacterKit.Boss;
using UnityEngine;

namespace CharacterKit.Visuals
{
    [DefaultExecutionOrder(100)]
    public class BossAnimationBridge : MonoBehaviour
    {
        [SerializeField] private BossBase _boss;
        [SerializeField] private Animator _animator;
        [SerializeField] private float _crossFadeDuration = 0.15f;
        [SerializeField] private float _speedDamp = 0.1f;

        private CharacterController _controller;
        private int _currentHash;

        private void Awake()
        {
            if (_boss == null) 
                _boss = GetComponent<BossBase>();

            if (_animator == null) 
                _animator = GetComponentInChildren<Animator>();

            _controller = _boss.GetComponent<CharacterController>();
            _animator.applyRootMotion = false;
        }

        private void OnEnable()
        {
            _boss.StateMachine.OnStateChanged += HandleStateChanged;
            _boss.OnAnimationRequested += HandleAnimationRequested;
        }
        private void OnDisable()
        {
            _boss.StateMachine.OnStateChanged -= HandleStateChanged;
            _boss.OnAnimationRequested -= HandleAnimationRequested;
        }

        private void Update()
        {
            // Gerçek hız (m/s). Blend Tree eşikleri de bu birimde girilir.
            float speed = _controller.velocity.Flat().magnitude;
            _animator.SetFloat(BossAnimations.Speed, speed, _speedDamp, Time.deltaTime);

            // Hız, boss'un kendi eksenine göre okunur: ileri/geri = Z, yan = X.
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
            if (next == _boss.Dead) 
                PlayState(BossAnimations.Death);
            else if (next == _boss.Chase || next == _boss.Strafe) 
                PlayState(BossAnimations.Locomotion);
            else if (next == _boss.PhaseTransition) 
                PlayState(BossAnimations.PhaseTransition);
            else if (next == _boss.Idle || next == _boss.Standby) 
                PlayState(BossAnimations.Idle);
        }
        private void PlayState(int hash)
        {
            if (hash != _currentHash) 
                Play(hash);
        }
        private void Play(int hash) => _animator.CrossFadeInFixedTime(hash, _crossFadeDuration);
    }
}
