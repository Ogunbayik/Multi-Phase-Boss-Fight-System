using System.Collections;
using CharacterKit.Game;
using UnityEngine;

namespace CharacterKit.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class EndScreenView : MonoBehaviour
    {
        [SerializeField] private EncounterController _encounter;
        [SerializeField] private GameObject _victoryPanel;
        [SerializeField] private GameObject _defeatPanel;
        [SerializeField] private float _fadeDuration = 0.6f;

        private CanvasGroup _group;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.alpha = 0f;
            _victoryPanel.SetActive(false);
            _defeatPanel.SetActive(false);
        }

        private void OnEnable() => _encounter.OnEncounterEnded += HandleEnded;
        private void OnDisable() => _encounter.OnEncounterEnded -= HandleEnded;

        private void HandleEnded(EncounterResult result)
        {
            _victoryPanel.SetActive(result == EncounterResult.Victory);
            _defeatPanel.SetActive(result == EncounterResult.Defeat);
            StartCoroutine(FadeIn());
        }

        private IEnumerator FadeIn()
        {
            float elapsed = 0f;

            while (elapsed < _fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                _group.alpha = Mathf.Clamp01(elapsed / _fadeDuration);
                yield return null;
            }

            _group.alpha = 1f;
        }
    }
}