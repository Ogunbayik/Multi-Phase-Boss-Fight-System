using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace CharacterKit.Feedback
{
    // Efekt prefab'larını havuzdan oynatır. Sahnede orijinde ve scale 1 ile durmalı.
    public class EffectSpawner : MonoBehaviour
    {
        private readonly Dictionary<PooledEffect, ObjectPool<PooledEffect>> _pools = new();

        public PooledEffect Spawn(PooledEffect prefab, Vector3 position, Quaternion rotation, float lifetime = 0f)
        {
            if (prefab == null) 
                return null;

            if (!_pools.TryGetValue(prefab, out ObjectPool<PooledEffect> pool))
            {
                pool = CreatePool(prefab);
                _pools.Add(prefab, pool);
            }

            PooledEffect effect = pool.Get();
            effect.transform.SetPositionAndRotation(position, rotation);
            effect.Play(lifetime);
            return effect;
        }

        private ObjectPool<PooledEffect> CreatePool(PooledEffect prefab)
        {
            ObjectPool<PooledEffect> pool = null;

            pool = new ObjectPool<PooledEffect>(
                createFunc: () =>
                {
                    PooledEffect effect = Instantiate(prefab, transform);
                    effect.Bind(pool.Release);
                    return effect;
                },
                actionOnGet: effect => effect.gameObject.SetActive(true),
                actionOnRelease: effect => effect.gameObject.SetActive(false),
                actionOnDestroy: effect => Destroy(effect.gameObject),
                collectionCheck: false,
                defaultCapacity: 4,
                maxSize: 32);

            return pool;
        }
    }
}
