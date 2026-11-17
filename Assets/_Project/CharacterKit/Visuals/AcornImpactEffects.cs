using CharacterKit.Boss;
using CharacterKit.Feedback;
using UnityEngine;

namespace CharacterKit.Visuals
{
    public class AcornImpactEffects : MonoBehaviour
    {
        [Header("Spawner References")]
        [SerializeField] private EffectSpawner _spawner;

        [Header("Launcher References")]
        [SerializeField] private AcornLauncher _launcher;

        [Header("VFX References")]
        [SerializeField] private PooledEffect _impactEffect;

        private void Awake()
        {
            if (_launcher == null)
                _launcher = GetComponentInParent<AcornLauncher>();

            if (_spawner == null)
                _spawner = FindAnyObjectByType<EffectSpawner>();
        }
        private void OnEnable() => _launcher.OnImpact += HandleImpact;
        private void OnDisable() => _launcher.OnImpact -= HandleImpact;

        private void HandleImpact(Vector3 point)
        {
            if (_spawner == null) 
                return;

            _spawner.Spawn(_impactEffect, point, Quaternion.identity);
        }
    }
}