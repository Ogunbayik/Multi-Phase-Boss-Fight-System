using System.Collections;
using UnityEngine;

namespace CharacterKit.Core
{
    public class HitStopController : MonoBehaviour
    {
        [Tooltip("Hitstop sırasındaki zaman ölçeği. 0 tam donma, 0.05 çok yavaş çekim.")]
        [SerializeField, Range(0f, 0.2f)] private float _frozenTimeScale = 0f;

        private Coroutine _routine;
        private float _endTime;
        private float _originalTimeScale = 1f;

        public void Trigger(float duration)
        {
            if (duration <= 0f) return;

            float end = Time.unscaledTime + duration;

            // Zaten donukken yeni vuruş gelirse süreyi uzat, yeniden başlatma.
            if (_routine != null)
            {
                _endTime = Mathf.Max(_endTime, end);
                return;
            }

            _endTime = end;
            _routine = StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            _originalTimeScale = Time.timeScale;
            Time.timeScale = _frozenTimeScale;

            while (Time.unscaledTime < _endTime)
                yield return null;

            Time.timeScale = _originalTimeScale;
            _routine = null;
        }

        private void OnDisable()
        {
            // Obje donukken kapanırsa zaman ölçeği takılı kalmasın.
            if (_routine == null) return;

            Time.timeScale = _originalTimeScale;
            _routine = null;
        }
    }
}
