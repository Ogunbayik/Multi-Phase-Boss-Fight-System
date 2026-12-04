using CharacterKit.Combat;
using CharacterKit.Core;
using CharacterKit.Player;
using UnityEngine;

namespace CharacterKit.Visuals
{
    // Oyuncunun durum değişimlerini ve saldırılarını Animator'a çevirir.
    // PlayerBase'den sonra çalışması için yürütme sırası yüksek.
    [DefaultExecutionOrder(100)]
    public class PlayerAnimationBridge : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private float _crossFadeDuration = 0.1f;
        [SerializeField] private float _speedDampTime = 0.1f;

        private PlayerBase _player;
        private Animator _animator;

        private void Awake()
        {
            if (_player == null)
                _player = GetComponentInParent<PlayerBase>();

            if (_animator == null)
                _animator = GetComponent<Animator>();

            // Hareketi kod yönetiyor, animasyon karakteri kaydırmasın.
            _animator.applyRootMotion = false;
        }
        private void OnEnable()
        {
            _player.StateMachine.OnStateChanged += HandleStateChanged;
            _player.OnAttackStarted += HandleAttackStarted;
            _player.OnCutsceneStarted += HandleCutsceneStarted;
        }
        private void OnDisable()
        {
            _player.StateMachine.OnStateChanged -= HandleStateChanged;
            _player.OnAttackStarted -= HandleAttackStarted;
        }

        // İlk state bu bileşenden önce ayarlanmış olabilir, mevcut durumu yakalar.
        private void Start()
        {
            if (_player.StateMachine.CurrentState != null)
                HandleStateChanged(null, _player.StateMachine.CurrentState);
        }

        private void Update()
        {
            float maxSpeed = _player.Config.MoveSpeed;
            float normalizedSpeed = maxSpeed > 0f ? _player.Motor.PlanarSpeed / maxSpeed : 0f;

            _animator.SetFloat(PlayerAnimations.SPEED_HASH, normalizedSpeed, _speedDampTime, Time.deltaTime);
        }
        private void HandleStateChanged(IState previous, IState next)
        {
            // Saldırı animasyonları HandleAttackStarted'dan gelir, combo adımı başına bir tane.
            if (next == _player.Locomotion)
                Play(PlayerAnimations.LOCOMOTION_HASH);

            else if (next == _player.Dodge)
                Play(PlayerAnimations.DODGE_HASH);

            else if (next == _player.Dead)
                Play(PlayerAnimations.DEATH_HASH);
        }
        private void HandleAttackStarted(MeleeAttackData data)
        {
            if (data.AnimationClip == null) 
                return;

            float speed = data.TotalTime > 0f ? data.AnimationLength / data.TotalTime : 1f;
            //_animator.SetFloat(PlayerAnimations.ATTACK_SPEED_HASH, speed);

            Play(data.AnimationHash);

            Debug.Log($"Attack anim: {data.AnimationClip.name}, speed: {speed:0.00}");
        }
        private void HandleCutsceneStarted() => Play(PlayerAnimations.LOCOMOTION_HASH);
        private void Play(int stateHash)
        {
            _animator.CrossFadeInFixedTime(stateHash, _crossFadeDuration);
        }
    }
}