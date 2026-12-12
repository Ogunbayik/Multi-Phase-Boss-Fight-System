using CharacterKit.Boss;
using CharacterKit.Core;
using CharacterKit.Player;
using CharacterKit.UI;
using CharacterKit.Contracts;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.Playables;

namespace CharacterKit.Game
{
    [RequireComponent(typeof(PlayableDirector))]
    public class IntroController : MonoBehaviour
    {
        private PlayableDirector _director;

        [Header("References")]
        [SerializeField] private EnvironmentController _environmentController;
        [SerializeField] private CameraController _cameraController;
        [SerializeField] private IntroTriggerZone _introZone;
        [SerializeField] private GameplayStateController _gameplayStateController;




        [Header("UI References")]
        [SerializeField] private FadeScreenView _fadeScreenView;


        [Header("Character References")]
        [SerializeField] private PlayerBase _player;
        [SerializeField] private BossBase _boss;

        private bool _isPlayed = false;
        private void Awake()
        {
            _director = GetComponent<PlayableDirector>();
        }
        private void OnEnable()
        {
            _introZone.OnEntered += IntroZone_OnEntered;
        }
        private void OnDisable()
        {
            _introZone.OnEntered -= IntroZone_OnEntered;
        }
        private void IntroZone_OnEntered()
        {
            if (_isPlayed)
                return;

            _isPlayed = true;
            PlayIntro().Forget();
        }
        private async UniTask PlayIntro()
        {
            CancellationToken token = destroyCancellationToken;

            //Boss starting dormantState..
            _gameplayStateController.SetState(GameplayState.Intro);
            _player.EnterCutscene();

            await _fadeScreenView.FadeToBlack();

            await UniTask.Delay(System.TimeSpan.FromSeconds(1f), cancellationToken: token);

            var done = new UniTaskCompletionSource();
            void OnStopped(PlayableDirector _) => done.TrySetResult();
            _director.stopped += OnStopped;

            _environmentController.EnterCutscene();
            _cameraController.EnterCutscene();
            _director.time = 0;
            _director.Play();
            _director.Evaluate();

            await _fadeScreenView.FadeFromBlack();

            RenderSettings.fog = true;

            await done.Task.AttachExternalCancellation(token);

            _director.stopped -= OnStopped;

            _environmentController.ExitCutscene();

            await _cameraController.ExitCutsceneAsync(token);

            _player.ExitCutscene();
            _boss.ExitCutscene();
            _gameplayStateController.SetState(GameplayState.Combat);
        }
    }
}
