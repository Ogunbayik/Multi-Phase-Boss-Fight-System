using CharacterKit.Combat;
using UnityEngine;

namespace CharacterKit.Boss
{
    // Merkezden büyüyen, içindekilere aralıklı hasar veren alan.
    // Faz geçişi ve nova saldırısı gibi farklı yerlerden başlatılır, alan hiçbirini bilmez.
    public class ExpandingField : MonoBehaviour
    {
        private const float GroundOffset = 0.03f;
        private const float MinTickInterval = 0.05f;

        [Tooltip("Alanı gösteren düz disk. Scale ile büyür.")]
        [SerializeField] private Transform _visual;

        private readonly MeleeHitDetector _hitDetector = new MeleeHitDetector();

        private GameObject _source;
        private LayerMask _hitLayers;
        private float _maxRadius;
        private float _duration;
        private float _damagePerTick;
        private float _tickInterval;
        private float _elapsed;
        private float _tickTimer;

        public bool IsActive { get; private set; }

        private void Awake() => _visual.gameObject.SetActive(false);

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
            SetRadius(0f);
            _visual.gameObject.SetActive(true);
            IsActive = true;
        }

        // Alanı erken kapatır (saldırı yarıda kesilirse, boss ölürse).
        public void End()
        {
            IsActive = false;
            _visual.gameObject.SetActive(false);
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
                End();
        }

        private void SetRadius(float radius)
        {
            float diameter = radius * 2f;
            _visual.localScale = new Vector3(diameter, 10f, diameter);
        }

#if UNITY_EDITOR
        // Play modunda bileşenin sağ üst menüsünden test edilir.
        [ContextMenu("Test Begin")]
        private void TestBegin()
        {
            BossBase boss = FindAnyObjectByType<BossBase>();
            Vector3 center = new Vector3(boss.transform.position.x, boss.Motor.FootY, boss.transform.position.z);

            Begin(center, boss.gameObject, boss.Config.HitLayers, 5f, 3f, 5f, 0.5f);
        }
#endif
    }
}
