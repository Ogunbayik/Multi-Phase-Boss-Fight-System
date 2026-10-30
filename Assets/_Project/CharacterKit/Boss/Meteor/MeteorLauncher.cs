using UnityEngine;
using UnityEngine.Pool;

namespace CharacterKit.Boss
{
    public class MeteorLauncher : MonoBehaviour
    {
        [SerializeField] private Meteor _prefab;
        [SerializeField] private int _defaultCapacity = 12;
        [SerializeField] private int _maxSize = 40;

        private ObjectPool<Meteor> _pool;

        private void Awake()
        {
            _pool = new ObjectPool<Meteor>(
                createFunc: CreateMeteor,
                actionOnGet: meteor => meteor.gameObject.SetActive(true),
                actionOnRelease: meteor => meteor.gameObject.SetActive(false),
                actionOnDestroy: meteor => Destroy(meteor.gameObject),
                collectionCheck: false,
                defaultCapacity: _defaultCapacity,
                maxSize: _maxSize);
        }

        public void Spawn(Vector3 impactPoint, float delay, float radius, float damage, LayerMask hitLayers)
        {
            Meteor meteor = _pool.Get();
            meteor.Launch(impactPoint, delay, radius, damage, hitLayers, gameObject);
        }

        private Meteor CreateMeteor()
        {
            Meteor meteor = Instantiate(_prefab);
            meteor.SetReleaseCallback(_pool.Release);

            return meteor;
        }
    }
}