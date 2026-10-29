using System.Collections.Generic;
using UnityEngine;

namespace CharacterKit.Combat
{
    public class MeleeHitDetector
    {
        private readonly HashSet<IDamageable> _alreadyHit = new HashSet<IDamageable>();
        private readonly Collider[] _buffer = new Collider[16];


        public void Reset() => _alreadyHit.Clear();

        public int Detect(Transform origin, MeleeAttackData data, LayerMask hitLayers, GameObject source)
        {
            return Detect(data.GetHitCenter(origin), origin.position, data.Radius, data.Damage, hitLayers, source);
        }

        public int Detect(Vector3 center, Vector3 originPosition, float radius, float damage,
                          LayerMask hitLayers, GameObject source)
        {
            int count = Physics.OverlapSphereNonAlloc(
                center, radius, _buffer, hitLayers, QueryTriggerInteraction.Ignore);

            int newHits = 0;

            for (int i = 0; i < count; i++)
            {
                Collider collider = _buffer[i];
                IDamageable damageable = collider.GetComponentInParent<IDamageable>();

                if (damageable == null || damageable.IsDead) 
                    continue;

                if (damageable is Component component && component.transform.IsChildOf(source.transform))
                    continue;

                if (!_alreadyHit.Add(damageable)) 
                    continue;

                Vector3 hitPoint = collider.ClosestPoint(center);
                Vector3 direction = hitPoint - originPosition;
                direction.y = 0f;
                direction.Normalize();

                damageable.TakeDamage(new DamageInfo(damage, source, hitPoint, direction));
                newHits++;
            }

            return newHits;
        }
    }
}