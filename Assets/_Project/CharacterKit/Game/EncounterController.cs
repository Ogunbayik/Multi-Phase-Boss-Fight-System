using System;
using System.Collections;
using CharacterKit.Combat;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace CharacterKit.Game
{
    public enum EncounterResult
    {
        Ongoing,
        Victory,
        Defeat
    }

    public class EncounterController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Health _playerHealth;
        [SerializeField] private Health _bossHealth;

        [Header("Settings")]
        [SerializeField] private InputActionReference _restartAction;
        [SerializeField] private float _victoryDelay = 1.5f;
        [SerializeField] private float _defeatDelay = 1f;

        public EncounterResult Result { get; private set; } = EncounterResult.Ongoing;

        public event Action<EncounterResult> OnEncounterEnded;

        private void OnEnable()
        {
            _playerHealth.OnDied += HandlePlayerDied;
            _bossHealth.OnDied += HandleBossDied;
        }

        private void OnDisable()
        {
            _playerHealth.OnDied -= HandlePlayerDied;
            _bossHealth.OnDied -= HandleBossDied;

            if (_restartAction == null) 
                return;

            _restartAction.action.performed -= HandleRestart;
            _restartAction.action.Disable();
        }

        private void HandlePlayerDied() => Finish(EncounterResult.Defeat, _defeatDelay);
        private void HandleBossDied() => Finish(EncounterResult.Victory, _victoryDelay);

        private void Finish(EncounterResult result, float delay)
        {
            if (Result != EncounterResult.Ongoing) 
                return;

            Result = result;
            StartCoroutine(ShowResult(delay));
        }

        private IEnumerator ShowResult(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);

            if (_restartAction != null)
            {
                _restartAction.action.Enable();
                _restartAction.action.performed += HandleRestart;
            }

            OnEncounterEnded?.Invoke(Result);
        }

        private void HandleRestart(InputAction.CallbackContext context)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}