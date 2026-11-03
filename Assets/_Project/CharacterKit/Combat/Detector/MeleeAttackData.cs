using UnityEngine;

namespace CharacterKit.Combat
{
    [CreateAssetMenu(fileName = "MeleeAttackData", menuName = "CharacterKit/Melee Attack Data")]
    public class MeleeAttackData : ScriptableObject
    {
        [Header("Damage")]
        [SerializeField] private float _damage = 10f;

        [Header("Hitbox")]
        [SerializeField] private float _range = 1.2f;
        [SerializeField] private float _radius = 1f;
        [SerializeField] private float _heightOffset = 1f;

        [Header("Timing (seconds)")]
        [SerializeField] private float _windupTime = 0.15f;
        [SerializeField] private float _activeTime = 0.1f;
        [SerializeField] private float _recoveryTime = 0.25f;

        [Header("Feel")]
        [SerializeField] private float _hitStopDuration = 0.05f;

        [Header("Animation")]
        [Tooltip("Animator'daki state'in adı klibin adıyla aynı olmalı. Süre ve hız klipten okunur.")]
        [SerializeField] private AnimationClip _animationClip;

        [Header("Combo")]
        [Tooltip("Sonraki vuruşa geçilebilecek en erken an, toplam sürenin oranı. 1 = animasyon bitmeden geçilmez.")]
        [SerializeField, Range(0f, 1f)] private float _comboWindowStart = 0.7f;

        private int _animationHash;

        public float Damage => _damage;
        public float Radius => _radius;
        public float ActiveStart => _windupTime;
        public float ActiveEnd => _windupTime + _activeTime;
        public float TotalTime => _windupTime + _activeTime + _recoveryTime;
        public float HitStopDuration => _hitStopDuration;
        public float ComboWindowTime => Mathf.Max(ActiveEnd, TotalTime * _comboWindowStart);
        public AnimationClip AnimationClip => _animationClip;
        public float AnimationLength => _animationClip != null ? _animationClip.length : 0f;
        public int AnimationHash
        {
            get
            {
                if (_animationHash == 0 && _animationClip != null)
                    _animationHash = Animator.StringToHash(_animationClip.name);

                return _animationHash;
            }
        }
        private void OnValidate() => _animationHash = 0;

     

        public Vector3 GetHitCenter(Transform origin)
        {
            return origin.position + origin.forward * _range + Vector3.up * _heightOffset;
        }
    }
}
