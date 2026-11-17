using CharacterKit.Combat;
using Unity.Cinemachine;
using UnityEngine;

namespace CharacterKit.Feedback
{
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public class CameraShakeOnDamage : MonoBehaviour
    {
        [Header("Shake Strength")]
        [SerializeField] private float _forcePerDamage = 0.05f;
        [SerializeField] private float _minForce = 0.2f;
        [SerializeField] private float _maxForce = 1.5f;

        private Health _health;
        private CinemachineImpulseSource _impulseSource;

        private void Awake()
        {
            if (_health == null)
                _health = GetComponentInParent<Health>();
            
            _impulseSource = GetComponent<CinemachineImpulseSource>();
        }

        private void OnEnable() => _health.OnTakeDamage += HandleDamage;
        private void OnDisable() => _health.OnTakeDamage -= HandleDamage;

        private void HandleDamage(DamageInfo info)
        {
            float force = Mathf.Clamp(info.Amount * _forcePerDamage, _minForce, _maxForce);
            _impulseSource.GenerateImpulseWithForce(force);
        }
    }
}
