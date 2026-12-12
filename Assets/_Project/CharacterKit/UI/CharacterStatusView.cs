using UnityEngine;
using CharacterKit.Contracts;
using DG.Tweening;

namespace CharacterKit.UI
{
    public class CharacterStatusView : MonoBehaviour
    {
        private const float VisibleAlpha = 1f;
        private const float HiddenAlpha = 0f;


        [Header("References")]
        [SerializeField] private GameplayStateController _gameplayStateController;
        [SerializeField] private CanvasGroup _canvasGroup;


        [Header("Duration Settings")]
        [SerializeField] private float _fadeDuration = 1f;

        private Tween _fadeTween;

        private void Awake()
        {
            if (_gameplayStateController == null)
                _gameplayStateController = FindAnyObjectByType<GameplayStateController>();
        }
        private void Start() => HideCharacterView();
        private void OnEnable()
        {
            if (_gameplayStateController != null)
                _gameplayStateController.OnStateChanged += GameplayController_OnStateChanged;
        }
        private void OnDisable()
        {
            if (_gameplayStateController != null)
                _gameplayStateController.OnStateChanged -= GameplayController_OnStateChanged;

            _fadeTween?.Kill();
        }

        private void GameplayController_OnStateChanged(GameplayState state)
        {
            float target = state == GameplayState.Combat ? VisibleAlpha : HiddenAlpha;

            _fadeTween?.Kill();
            _fadeTween = _canvasGroup.DOFade(target, _fadeDuration).SetLink(gameObject);
        }
        private void HideCharacterView() => _canvasGroup.alpha = HiddenAlpha;
    }
}
