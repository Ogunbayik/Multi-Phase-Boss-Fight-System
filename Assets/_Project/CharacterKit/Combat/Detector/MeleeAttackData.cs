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

        public float Damage => _damage;
        public float Radius => _radius;

        public float ActiveStart => _windupTime;
        public float ActiveEnd => _windupTime + _activeTime;
        public float TotalTime => _windupTime + _activeTime + _recoveryTime;
        public float HitStopDuration => _hitStopDuration;


        public Vector3 GetHitCenter(Transform origin)
        {
            return origin.position + origin.forward * _range + Vector3.up * _heightOffset;
        }
    }
}
