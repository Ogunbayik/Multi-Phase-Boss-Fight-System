using UnityEngine;

namespace CharacterKit.Boss
{
    [CreateAssetMenu(fileName = "MeteorRainData", menuName = "CharacterKit/Meteor Rain Data")]
    public class MeteorRainData : ScriptableObject
    {
        [Header("Meteor")]
        [SerializeField] private float _damage = 20f;
        [SerializeField] private float _impactRadius = 2.5f;
        [Tooltip("Uyarı alanı göründükten kaç saniye sonra meteor düşer.")]
        [SerializeField] private float _fallDelay = 1.2f;
        [Tooltip("Meteorlar oyuncunun etrafında bu yarıçap içinde rastgele bir noktaya düşer.")]
        [SerializeField] private float _aimRadius = 3f;

        [Header("Timing (seconds)")]
        [SerializeField] private float _windupTime = 1f;
        [SerializeField] private float _duration = 10f;
        [SerializeField] private float _interval = 0.5f;
        [Tooltip("Kalkan indikten sonra boss'un savunmasız kaldığı süre.")]
        [SerializeField] private float _recoveryTime = 3f;

        [Header("Usage")]
        [SerializeField] private float _idealDistance = 5f;
        [SerializeField] private float _maxDistance = 14f;
        [SerializeField] private float _cooldown = 20f;


        [Header("Animation")]
        [SerializeField] private AnimationClip _windupClip;
        [Tooltip("Loop Time açık olmalı.")]
        [SerializeField] private AnimationClip _rainClip;
        [SerializeField] private AnimationClip _recoveryClip;

        public float Damage => _damage;
        public float ImpactRadius => _impactRadius;
        public float FallDelay => _fallDelay;
        public float AimRadius => _aimRadius;
        public float WindupTime => _windupTime;
        public float Duration => _duration;
        public float Interval => _interval;
        public float IdealDistance => _idealDistance;
        public float MaxDistance => _maxDistance;
        public float Cooldown => _cooldown;
        public float RainEndTime => _windupTime + _duration;
        public float TotalTime => RainEndTime + _recoveryTime;
        public AnimationClip WindupClip => _windupClip;
        public AnimationClip RainClip => _rainClip;
        public AnimationClip RecoveryClip => _recoveryClip;
        public float RecoveryTime => _recoveryTime;
    }
}