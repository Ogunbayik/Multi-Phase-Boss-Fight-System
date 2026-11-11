using UnityEngine;

namespace CharacterKit.Boss
{
    [CreateAssetMenu(fileName = "RangedAttackData", menuName = "CharacterKit/Ranged Attack Data")]
    public class RangedAttackData : ScriptableObject
    {
        [Header("Projectile")]
        [SerializeField] private float _damage = 12f;
        [SerializeField] private float _projectileSpeed = 14f;
        [SerializeField] private float _lifetime = 3f;
        [SerializeField, Min(1)] private int _projectileCount = 3;
        [Tooltip("Mermi demetinin toplam açısı (derece).")]
        [SerializeField] private float _spreadAngle = 16f;

        [Header("Timing (seconds)")]
        [SerializeField] private float _windupTime = 0.7f;
        [SerializeField] private float _recoveryTime = 0.8f;

        [Header("Usage")]
        [SerializeField] private float _minDistance = 4f;
        [SerializeField] private float _idealMinDistance = 7f;
        [SerializeField] private float _idealMaxDistance = 12f;
        [SerializeField] private float _maxDistance = 16f;
        [SerializeField] private float _cooldown = 4f;

        [Header("Animation")]
        [Tooltip("Hazırlık, ateş ve toparlanmayı içeren tek klip. Elin bıraktığı an WindupTime'a denk gelmeli.")]
        [SerializeField] private AnimationClip _animationClip;

        public float Damage => _damage;
        public float ProjectileSpeed => _projectileSpeed;
        public float Lifetime => _lifetime;
        public int ProjectileCount => _projectileCount;
        public float SpreadAngle => _spreadAngle;
        public float WindupTime => _windupTime;
        public float MinDistance => _minDistance;
        public float IdealMinDistance => _idealMinDistance;
        public float IdealMaxDistance => _idealMaxDistance;
        public float MaxDistance => _maxDistance;
        public float Cooldown => _cooldown;
        public float TotalTime => _windupTime + _recoveryTime;
        public AnimationClip AnimationClip => _animationClip;
    }
}