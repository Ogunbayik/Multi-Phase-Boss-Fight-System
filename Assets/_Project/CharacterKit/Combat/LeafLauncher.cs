using UnityEngine;
using UnityEngine.Pool;

namespace CharacterKit.Combat
{
    // Mermileri havuzdan alır ve ateşler. Her atışta Instantiate/Destroy yapmaz.
    public class LeafLauncher : MonoBehaviour
    {
        [Header("Projectile References")]
        [SerializeField] private Leaf _prefab;

        [Header("Transform References")]
        [SerializeField] private Transform _muzzle;

        [Header("Pool Settings")]
        [SerializeField] private int _defaultCapacity = 8;
        [SerializeField] private int _maxSize = 32;

        private ObjectPool<Leaf> _pool;

        private void Awake()
        {
            _pool = new ObjectPool<Leaf>(
                createFunc: CreateProjectile,
                actionOnGet: projectile => projectile.gameObject.SetActive(true),
                actionOnRelease: projectile => projectile.gameObject.SetActive(false),
                actionOnDestroy: projectile => Destroy(projectile.gameObject),
                collectionCheck: false,
                defaultCapacity: _defaultCapacity,
                maxSize: _maxSize);
        }

        public void Fire(Vector3 direction, float damage, float speed, float lifetime, LayerMask hitLayers)
        {
            Leaf projectile = _pool.Get();
            Vector3 origin = _muzzle != null ? _muzzle.position : transform.position;

            projectile.Launch(origin, direction, damage, speed, lifetime, hitLayers, gameObject);
        }

        private Leaf CreateProjectile()
        {
            Leaf projectile = Instantiate(_prefab);
            projectile.SetReleaseCallback(_pool.Release);

            return projectile;
        }
    }
}