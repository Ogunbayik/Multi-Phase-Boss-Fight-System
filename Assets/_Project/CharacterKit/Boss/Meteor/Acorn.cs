using System;
using CharacterKit.Combat;
using UnityEngine;

namespace CharacterKit.Boss
{
    // Yerde uyarı alanı gösterir, gövdesi düşer, çarpınca alan hasarı verir.
    public class Acorn : MonoBehaviour
    {
        public event Action<Vector3> OnImpact;


        [Header("Transform References")]
        [SerializeField] private Transform _model;
        [SerializeField] private Transform _marker;
        [SerializeField] private Transform _markerFill;

        [Header("Spawn Settings")]
        [SerializeField] private float _startHeight = 18f;

        private readonly MeleeHitDetector _hitDetector = new MeleeHitDetector();

        private Action<Acorn> _release;
        private GameObject _source;
        private LayerMask _hitLayers;
        private Vector3 _impactPoint;
        private float _radius;
        private float _damage;
        private float _delay;
        private float _elapsed;

        public void SetReleaseCallback(Action<Acorn> release) => _release = release;

        public void Launch(Vector3 impactPoint, float delay, float radius, float damage,
                           LayerMask hitLayers, GameObject source)
        {
            _impactPoint = impactPoint;
            _delay = Mathf.Max(0.01f, delay);
            _radius = radius;
            _damage = damage;
            _hitLayers = hitLayers;
            _source = source;
            _elapsed = 0f;
            _hitDetector.Reset();

            // Uyarı diskleri zemine yapışmasın diye çok az yukarıda durur.
            transform.position = impactPoint + Vector3.up * 0.03f;

            float diameter = radius * 2f;
            _marker.localScale = new Vector3(diameter, 0.01f, diameter);
            _markerFill.localScale = new Vector3(0f, 0.02f, 0f);
            _model.position = impactPoint + Vector3.up * _startHeight;
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(_elapsed / _delay);
            float diameter = _radius * 2f;

            // İç disk uyarı süresince dolar, gövde hızlanarak düşer.
            _markerFill.localScale = new Vector3(diameter * t, 0.02f, diameter * t);
            _model.position = Vector3.Lerp(_impactPoint + Vector3.up * _startHeight, _impactPoint, t * t);

            if (t < 1f) 
                return;

            _hitDetector.Detect(_impactPoint, _impactPoint, _radius, _damage, _hitLayers, _source);
            OnImpact?.Invoke(_impactPoint);
            _release?.Invoke(this);
        }
    }
}