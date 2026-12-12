using CharacterKit.Combat;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace CharacterKit.UI
{
    public class HealthBarView : MonoBehaviour
    {
        private const float WARNING_HEALTH_PERCENTAGE = 0.5f;
        private const float CRITICAL_HEALTH_PERCENTAGE = 0.25f;
      


        [Header("References")]
        [SerializeField] private Health _health;


        [Header("UI References")]
        [SerializeField] private Image _fill;
        [SerializeField] private Image _trail;

        [Header("Trail")]
        [SerializeField] private float _trailDelay = 0.4f;
        [SerializeField] private float _trailSpeed = 0.6f;

        [FormerlySerializedAs("_isPlayer")]
        [SerializeField] private bool _changeColorByHealth;
        [SerializeField] private Color _healthyColor;
        [SerializeField] private Color _warningColor;
        [SerializeField] private Color _criticalColor;


        [Header("Duration Settings")]
        [SerializeField] private float _colorChangeDuration = 0.5f;

        private float _target;
        private float _trailTimer;
        private void OnEnable()
        {
            _health.OnHealthChanged += HandleHealthChanged;
          
        }
        private void OnDisable()
        {
            _health.OnHealthChanged -= HandleHealthChanged;
            
        }
        private void Start()
        {
            _target = _health.Max > 0f ? _health.CurrentHealth / _health.Max : 0f;
            _fill.fillAmount = _target;
            ApplyColor(percentage: _target, instant: true);

            if (_trail != null)
                _trail.fillAmount = _target;
        }
        private void HandleHealthChanged(float current, float max)
        {
            _target = max > 0f ? current / max : 0f;
            _fill.fillAmount = _target;
            _trailTimer = _trailDelay;

            ApplyColor(percentage: _target, instant: false);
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
        private void ApplyColor(float percentage, bool instant)
        {
            if (!_changeColorByHealth)
                return;

            Color targetColor = percentage < CRITICAL_HEALTH_PERCENTAGE ? _criticalColor
                : percentage < WARNING_HEALTH_PERCENTAGE ? _warningColor
                : _healthyColor;

            _fill.DOKill();

            if (instant)
                _fill.color = targetColor;
            else
                _fill.DOColor(targetColor, _colorChangeDuration).SetLink(gameObject);
        }

        private void HandleColorChanged(float percentage)
        {
            if (!_changeColorByHealth)
                return;

            Color targetColor = _healthyColor;

            if (percentage < CRITICAL_HEALTH_PERCENTAGE)
                targetColor = _criticalColor;
            else if (percentage < WARNING_HEALTH_PERCENTAGE)
                targetColor = _warningColor;
            else
                targetColor = _healthyColor;

            _fill.DOKill();
            _fill.DOColor(targetColor, _colorChangeDuration);
        }
    }
}