using CharacterKit.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace CharacterKit.UI
{
    public class HealthBarView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Health _health;
        [SerializeField] private Image _fill;
        [SerializeField] private Image _trail;

        [Header("Trail")]
        [SerializeField] private float _trailDelay = 0.4f;
        [SerializeField] private float _trailSpeed = 0.6f;

        private float _target;
        private float _trailTimer;

        private void OnEnable() => _health.OnHealthChanged += HandleHealthChanged;
        private void OnDisable() => _health.OnHealthChanged -= HandleHealthChanged;

        private void Start()
        {
            _target = _health.Max > 0f ? _health.CurrentHealth / _health.Max : 0f;
            _fill.fillAmount = _target;

            if (_trail != null)
                _trail.fillAmount = _target;
        }
        
        private void HandleHealthChanged(float current, float max)
        {
            _target = max > 0f ? current / max : 0f;
            _fill.fillAmount = _target;
            _trailTimer = _trailDelay;
        }

        private void Update()
        {
            if (_trail == null) 
                return;

            if (_trail.fillAmount <= _target)
            {
                _trail.fillAmount = _target;
                return;
            }

            if (_trailTimer > 0f)
            {
                _trailTimer -= Time.deltaTime;
                return;
            }

            _trail.fillAmount = Mathf.MoveTowards(_trail.fillAmount, _target, _trailSpeed * Time.deltaTime);
        }
    }
}