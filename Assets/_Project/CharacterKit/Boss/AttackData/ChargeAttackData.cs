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