using CharacterKit.Combat;
using UnityEngine;

namespace CharacterKit.Feedback
{
    public class HitEffectOnDamage : MonoBehaviour
    {
        [Header("Spawner References")]
        [SerializeField] private EffectSpawner _spawner;


        [Header("VFX References")]
        [SerializeField] private PooledEffect _hitEffect;

        [Header("Offset Settings")]
        [Tooltip("Efektin doğduğu yükseklik (göğüs hizası).")]
        [SerializeField] private float _heightOffset = 1.2f;

        private Health _health;

        private void Awake()
        {
            if (_spawner == null)
                _spawner = FindAnyObjectByType<EffectSpawner>();

            _health = GetComponentInParent<Health>();
        }
        private void OnEnable() => _health.OnTakeDamage += HandleDamage;
        private void OnDisable() => _health.OnTakeDamage -= HandleDamage;

        private void HandleDamage(DamageInfo info)
        {
            if (_spawner == null) 
                return;

            Vector3 position = transform.position + Vector3.up * _heightOffset;

            // Kıvılcımlar vuruşun geldiği yöne doğru saçılır.
            Vector3 toAttacker = -info.Direction;
            Quaternion rotation = toAttacker.sqrMagnitude > 0.001f
                ? Quaternion.LookRotation(toAttacker)
                : Quaternion.identity;

            _spawner.Spawn(_hitEffect, position, rotation);
        }
    }
}
