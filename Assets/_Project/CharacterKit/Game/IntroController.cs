using UnityEngine;
using CharacterKit.Core;
using CharacterKit.UI;
using CharacterKit.Player;
using CharacterKit.Boss;
using UnityEngine.Playables;
using Cysharp.Threading.Tasks;

namespace CharacterKit.Game
{
    public class IntroController : MonoBehaviour
    {
        private PlayableDirector _director;

        [Header("Trigger References")]
        [SerializeField] private IntroTriggerZone _introZone;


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
            //Boss starting dormantState..
            _player.EnterCutscene();

            await _fadeScreenView.FadeToBlack();

            var done = new UniTaskCompletionSource();
            void OnStopped(PlayableDirector _) => done.TrySetResult();
            _director.stopped += OnStopped;

            _director.time = 0;
            _director.Play();
            await _fadeScreenView.FadeFromBlack();

            await done.Task;

            _director.stopped -= OnStopped;

            _player.ExitCutscene();
            _boss.ExitCutscene();
        }
    }
}
