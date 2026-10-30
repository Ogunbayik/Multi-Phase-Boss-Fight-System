using System;
using UnityEngine;

namespace CharacterKit.Combat
{
    // Düz uçan mermi. Hasarı SphereCast ile verir, fizik motoruna ve Rigidbody'ye ihtiyaç duymaz.
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float _radius = 0.3f;

        private Action<Projectile> _release;
        private GameObject _source;
        private LayerMask _hitLayers;
        private Vector3 _direction;
        private float _damage;
        private float _speed;
        private float _lifeLeft;

        public void SetReleaseCallback(Action<Projectile> release) => _release = release;

        public void Launch(Vector3 position, Vector3 direction, float damage, float speed,
                           float lifetime, LayerMask hitLayers, GameObject source)
        {
            _direction = direction.normalized;
            _damage = damage;
            _speed = speed;
            _lifeLeft = lifetime;
            _hitLayers = hitLayers;
            _source = source;

            transform.SetPositionAndRotation(position, Quaternion.LookRotation(_direction));
        }

        private void Update()
        {
            float step = _speed * Time.deltaTime;

            if (step <= 0f) 
                return; 

            if (Physics.SphereCast(transform.position, _radius, _direction, out RaycastHit hit,
                    step, _hitLayers, QueryTriggerInteraction.Ignore))
            {
                IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();

                if (damageable != null && !damageable.IsDead)
                    damageable.TakeDamage(new DamageInfo(_damage, _source, hit.point, _direction));

                _release?.Invoke(this);
                return;
            }

            transform.position += _direction * step;
            _lifeLeft -= Time.deltaTime;

            if (_lifeLeft <= 0f) 
                _release?.Invoke(this);
        }
    }
}