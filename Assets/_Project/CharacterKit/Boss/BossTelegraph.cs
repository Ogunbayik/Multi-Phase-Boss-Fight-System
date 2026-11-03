using System.Collections;
using UnityEngine;

namespace CharacterKit.Boss
{
    [RequireComponent(typeof(BossBase))]
    public class BossTelegraph : MonoBehaviour
    {
        [Header("Renderer References")]
        [SerializeField] private SkinnedMeshRenderer _renderer;

        [Header("Color Settings")]
        [SerializeField] private Color _warningColor = Color.yellow;

        private BossBase _boss;
        private Color _baseColor;
        private Coroutine _routine;

        private void Awake()
        {
            _boss = GetComponent<BossBase>();

            if (_renderer == null)
                _renderer = GetComponentInChildren<SkinnedMeshRenderer>();

            _baseColor = _renderer.material.color;
        }

        private void OnEnable() => _boss.OnTelegraphStarted += HandleTelegraph;

        private void OnDisable()
        {
            _boss.OnTelegraphStarted -= HandleTelegraph;

            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
                _renderer.material.color = _baseColor;
            }
        }

        private void HandleTelegraph(float duration)
        {
            if (_routine != null) 
                StopCoroutine(_routine);

            _routine = StartCoroutine(Flash(duration));
        }

        private IEnumerator Flash(float duration)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                _renderer.material.color = Color.Lerp(_baseColor, _warningColor, elapsed / duration);
                yield return null;
            }

            _renderer.material.color = _baseColor;
            _routine = null;
        }
    }
}