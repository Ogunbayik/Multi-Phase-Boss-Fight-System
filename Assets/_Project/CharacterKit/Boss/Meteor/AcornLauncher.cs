using System;
using UnityEngine;
using UnityEngine.Pool;

namespace CharacterKit.Boss
{
    public class AcornLauncher : MonoBehaviour
    {
        public event Action<Vector3> OnImpact;

        [Header("Projectile References")]
        [SerializeField] private Acorn _prefab;

        [Header("Pool Settings")]
        [SerializeField] private int _defaultCapacity = 12;
        [SerializeField] private int _maxSize = 40;

        private ObjectPool<Acorn> _pool;

        private void Awake()
        {
            _pool = new ObjectPool<Acorn>(
                createFunc: CreateMeteor,
                actionOnGet: acorn => acorn.gameObject.SetActive(true),
                actionOnRelease: acorn => acorn.gameObject.SetActive(false),
                actionOnDestroy: acorn => { acorn.OnImpact -= HandleImpact; Destroy(acorn.gameObject); },
                collectionCheck: false,
                defaultCapacity: _defaultCapacity,
                maxSize: _maxSize);
        }

        public void Spawn(Vector3 impactPoint, float delay, float radius, float damage, LayerMask hitLayers)
        {
            Acorn meteor = _pool.Get();
            meteor.Launch(impactPoint, delay, radius, damage, hitLayers, gameObject);
        }
        private Acorn CreateMeteor()
        {
            Acorn acorn = Instantiate(_prefab);
            acorn.SetReleaseCallback(_pool.Release);

            acorn.OnImpact += HandleImpact;

            return acorn;
        }
        private void HandleImpact(Vector3 point) => OnImpact?.Invoke(point);
    }
}