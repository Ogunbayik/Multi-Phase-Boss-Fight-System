using CharacterKit.Combat;
using UnityEngine;

namespace CharacterKit.Boss
{
    [CreateAssetMenu(fileName = "ChargeAttackData", menuName = "CharacterKit/Charge Attack Data")]
    public class ChargeAttackData : ScriptableObject
    {
        [Header("Damage")]
        [SerializeField] private float _damage = 25f;
        [SerializeField] private float _hitRadius = 1.4f;

        [Header("Timing (seconds)")]
        [SerializeField] private float _windupTime = 0.8f;
        [SerializeField] private float _chargeDuration = 0.6f;
        [SerializeField] private float _recoveryTime = 1f;

        [Header("Movement")]
        [SerializeField] private float _chargeSpeed = 14f;

        [Header("Usage")]
        [SerializeField] private float _minDistance = 3f;
        [SerializeField] private float _falloffDistance = 3f;
        [SerializeField] private float _cooldown = 6f;

        [Header("Animation")]
        [SerializeField] private AnimationClip _roarClip;
        [Tooltip("Loop Time açık olmalı.")]
        [SerializeField] private AnimationClip _runClip;
        [Tooltip("Koşu klibinin oynatma hızı. Ayak kaymasını gidermek için artırın.")]
        [SerializeField] private float _runAnimationSpeed = 2f;

        [Header("Run")]
        [Tooltip("Oyuncu yana kaçarsa sonsuza kadar koşmasın.")]
        [SerializeField] private float _maxRunDuration = 1.2f;
        [Tooltip("Oyuncuya bu mesafeye gelince koşu biter, vuruşa geçilir.")]
        [SerializeField] private float _strikeRange = 2.5f;

        [Header("Strike")]
        [SerializeField] private MeleeAttackData _strike;

        public AnimationClip RoarClip => _roarClip;
        public AnimationClip RunClip => _runClip;
        public float RunAnimationSpeed => _runAnimationSpeed;
        public float MaxRunDuration => _maxRunDuration;
        public float StrikeRange => _strikeRange;
        public MeleeAttackData Strike => _strike;

        public float Damage => _damage;
        public float HitRadius => _hitRadius;
        public float WindupTime => _windupTime;
        public float ChargeSpeed => _chargeSpeed;
        public float MinDistance => _minDistance;
        public float MaxDistance => Reach + _falloffDistance;
        public float Cooldown => _cooldown;
        public float Reach => _chargeSpeed * _chargeDuration;

        public float ChargeEndTime => _windupTime + _chargeDuration;
        public float TotalTime => ChargeEndTime + _recoveryTime;
    }
}