using CharacterKit.Combat;
using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.VFX;

namespace CharacterKit.Boss
{
    public class ExpandingField : MonoBehaviour
    {
        private static readonly int RadiusPropertyId = Shader.PropertyToID("Radius");
        private const float GroundOffset = 0.03f;
        private const float MinTickInterval = 0.05f;

        [Tooltip("Alanı gösteren düz disk. Scale ile büyür.")]
        [Header("Visual References")]
        [SerializeField] private Transform _fieldVisual;
        [SerializeField] private VisualEffect _rainEffect;


        [Header("Animation Settings")]
        [SerializeField] private float _delayDuration;


        [Header("Cylinder Settings")]
        [SerializeField] private float _fieldScale;
        [SerializeField] private float _fieldYScale;

        private readonly MeleeHitDetector _hitDetector = new MeleeHitDetector();


        private GameObject _source;
        private LayerMask _hitLayers;
        private float _maxRadius;
        private float _duration;
        private float _damagePerTick;
        private float _tickInterval;
        private float _elapsed;
        private float _tickTimer;
        private float _startRadius;
        private float _currentRadius;

        public bool IsActive { get; private set; }

        private void Awake() => _rainEffect = GetComponentInChildren<VisualEffect>();
        private void Start()
        {
            _rainEffect.Stop();
            _fieldVisual.gameObject.SetActive(false);
            _currentRadius = _rainEffect.GetFloat(RadiusPropertyId);
            _startRadius = _currentRadius;
        }
        public void Begin(Vector3 center, GameObject source, LayerMask hitLayers,
                          float maxRadius, float duration, float damagePerTick, float tickInterval)
        {
            _source = source;
            _hitLayers = hitLayers;
            _maxRadius = maxRadius;
            _duration = Mathf.Max(0.01f, duration);
            _damagePerTick = damagePerTick;
            _tickInterval = Mathf.Max(MinTickInterval, tickInterval);
            _elapsed = 0f;
            _tickTimer = 0f;

            transform.position = center + Vector3.up * GroundOffset;
            SetRadius(_startRadius);
            _fieldVisual.gameObject.SetActive(true);
            _rainEffect.Play();
            IsActive = true;
        }
        private void Update()
        {
            if (!IsActive)
                return;

            _elapsed += Time.deltaTime;
            float radius = _maxRadius * Mathf.Clamp01(_elapsed / _duration);
            SetRadius(radius);

            _tickTimer -= Time.deltaTime;
            if (_tickTimer <= 0f)
            {
                _tickTimer += _tickInterval;

                // Reset, her tick'te aynı hedefin yeniden hasar almasını sağlar.
                _hitDetector.Reset();
                Vector3 center = transform.position;
                _hitDetector.Detect(center, center, radius, _damagePerTick, _hitLayers, _source);
            }

            // Tamamen büyüyünce kendiliğinden kapanır, çağıran unutsa bile sızıntı olmaz.
            if (_elapsed >= _duration)
                End().Forget();
        }
        public async UniTask End()
        {
            await UniTask.Delay(System.TimeSpan.FromSeconds(_delayDuration));

            IsActive = false;
            _fieldVisual.gameObject.SetActive(false);
            _rainEffect.Stop();
        }
        private void SetRadius(float radius)
        {
            float diameter = radius * _fieldScale;
            _fieldVisual.localScale = new Vector3(diameter, _fieldYScale, diameter);
            _rainEffect.SetFloat(RadiusPropertyId, radius);
        }
    }
}
