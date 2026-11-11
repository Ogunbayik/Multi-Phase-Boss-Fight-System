using System;
using UnityEngine;

namespace CharacterKit.Feedback
{
    // Efekt prefab'ının köküne eklenir. Particle System'ler bitince kendini havuza geri verir.
    public class PooledEffect : MonoBehaviour
    {
        [Tooltip("Hitstop sırasında (timeScale ~0) da akması gereken efektler için açın.")]
        [SerializeField] private bool _useUnscaledTime;

        private ParticleSystem[] _systems;
        private Action<PooledEffect> _release;
        private float _stopTime;
        private bool _stopRequested;

        private void Awake()
        {
            _systems = GetComponentsInChildren<ParticleSystem>(true);

            if (!_useUnscaledTime) 
                return;

            foreach (ParticleSystem system in _systems)
            {
                ParticleSystem.MainModule main = system.main;
                main.useUnscaledTime = true;
            }
        }

        // Spawner havuzu kurarken çağırır: bitince nereye dönüleceğini bildirir.
        internal void Bind(Action<PooledEffect> release) => _release = release;

        // lifetime > 0: o süre sonra yayını keser, parçacıklar sönünce havuza döner.
        // lifetime = 0: parçacıklar kendiliğinden bitince döner (döngülü efektlerde Stop() gerekir).
        public void Play(float lifetime = 0f)
        {
            _stopTime = lifetime > 0f ? Time.unscaledTime + lifetime : 0f;
            _stopRequested = false;

            foreach (ParticleSystem system in _systems)
            {
                system.Clear(false);
                system.Play(false);
            }
        }

        // Yeni parçacık üretmeyi keser. Mevcutlar sönünce efekt havuza döner.
        public void Stop()
        {
            _stopRequested = true;

            foreach (ParticleSystem system in _systems)
                system.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }

        private void Update()
        {
            bool timedPending = _stopTime > 0f && !_stopRequested;

            if (timedPending && Time.unscaledTime >= _stopTime)
            {
                Stop();
                timedPending = false;
            }

            if (!timedPending && !IsAlive())
                _release?.Invoke(this);
        }

        private bool IsAlive()
        {
            foreach (ParticleSystem system in _systems)
            {
                if (system.IsAlive(false)) 
                    return true;
            }

            return false;
        }
    }
}
