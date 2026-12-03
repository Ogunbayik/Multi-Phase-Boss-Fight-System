using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;


namespace CharacterKit.UI
{
    public class FadeScreenView : MonoBehaviour
    {
        [Header("Image References")]
        [SerializeField] private Image _fadeImage;

        [Header("Canvas References")]
        [SerializeField] private CanvasGroup _canvasGroup;


        [Header("Fade Settings")]
        [SerializeField] private float _fadeDuration;

        private Sequence _fadeSequence;
        private void Awake()
        {
            _canvasGroup.alpha = 0f;
            _fadeImage.fillAmount = 0f;
        }
        public UniTask FadeToBlack() => Fade(1f);
        public UniTask FadeFromBlack() => Fade(0f);
        private async UniTask Fade(float target)
        {
            // Çalışan bir fade varsa durdur, çakışmasın.
            _fadeSequence?.Kill();
            _canvasGroup.blocksRaycasts = true;

            _fadeSequence = DOTween.Sequence()
                .Append(_canvasGroup.DOFade(target, _fadeDuration))
                .Join(_fadeImage.DOFillAmount(target, _fadeDuration))
                .SetUpdate(true)        // timeScale 0 olsa da çalışır
                .SetLink(gameObject);   // obje yok edilirse tween de ölür

            await _fadeSequence.AsyncWaitForCompletion();

            _canvasGroup.blocksRaycasts = target > 0f;
        }
    }
}
