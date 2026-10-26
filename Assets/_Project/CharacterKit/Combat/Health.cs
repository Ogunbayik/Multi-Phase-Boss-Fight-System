using System;
using UnityEngine;

namespace CharacterKit.Combat
{
    public class Health : MonoBehaviour, IDamageable
    {
        [Header("Health Settings")]
        [SerializeField] private float _maxHealth = 100f;

        public float CurrentHealth { get; private set; }
        public float Max => _maxHealth;
        public bool IsDead => CurrentHealth <= 0f;


        public bool IsInvulnerable { get; set; }


        public event Action<float, float> OnHealthChanged;
        public event Action<DamageInfo> OnTakeDamage;
        public event Action OnDied;
        private void Awake()
        {
            CurrentHealth = _maxHealth;
        }
        public void TakeDamage(DamageInfo info)
        {
            if (IsDead || IsInvulnerable || info.Amount <= 0f) 
                return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - info.Amount);

            OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);
            OnTakeDamage?.Invoke(info);

            if (IsDead)
            {
                OnDied?.Invoke();
            }
        }
        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f) 
                return;

            CurrentHealth = Mathf.Min(_maxHealth, CurrentHealth + amount);
            OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);
        }

        [ContextMenu("Test: Take 10 damage")]
        private void DebugTakeDamage()
        {
            TakeDamage(new DamageInfo(10f, gameObject, transform.position, Vector3.zero));
            Debug.Log($"HP: {CurrentHealth}/{Max}", this);
        }
    }
}

