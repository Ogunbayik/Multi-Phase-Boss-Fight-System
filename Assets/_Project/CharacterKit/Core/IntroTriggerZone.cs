using UnityEngine;
using CharacterKit.Core;
using UnityEngine.Playables;
using System;

namespace CharacterKit.Core
{
    [RequireComponent(typeof(BoxCollider))]
    public class IntroTriggerZone : MonoBehaviour
    {
        [Header("Layer Settings")]
        [SerializeField] private LayerMask _layers;

        public event Action OnEntered;

        private bool _isTriggered = false;
        private void Reset() => GetComponent<BoxCollider>().isTrigger = true;
        private void OnTriggerEnter(Collider other)
        {
            if (_isTriggered)
                return;

            if ((_layers.value & (1 << other.gameObject.layer)) == 0)
                return;

            _isTriggered = true;
            OnEntered?.Invoke();
        }

    }
}
