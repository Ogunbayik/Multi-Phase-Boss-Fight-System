using UnityEngine;

namespace CharacterKit.Combat
{
    public class DamageLogger : MonoBehaviour
    {
        private Health _health;

        private void Awake() => _health = GetComponent<Health>();
        private void OnEnable() => _health.OnTakeDamage += Log;
        private void OnDisable() => _health.OnTakeDamage -= Log;

        private void Log(DamageInfo info) =>
            Debug.Log($"{name} took {info.Amount}, HP {_health.CurrentHealth}/{_health.Max}", this);
    }
}

