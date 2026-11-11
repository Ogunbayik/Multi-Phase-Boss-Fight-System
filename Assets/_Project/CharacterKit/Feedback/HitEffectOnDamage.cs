using CharacterKit.Combat;
using UnityEngine;

namespace CharacterKit.Feedback
{
    [RequireComponent(typeof(Health))]
    public class HitEffectOnDamage : MonoBehaviour
    {
        [SerializeField] private EffectSpawner _spawner;
        [SerializeField] private PooledEffect _effect;
        [Tooltip("Efektin doğduğu yükseklik (göğüs hizası).")]
        [SerializeField] private float _heightOffset = 1.2f;

        private Health _health;

        private void Awake() => _health = GetComponent<Health>();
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

            _spawner.Spawn(_effect, position, rotation);
        }
    }
}
