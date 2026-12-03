using System;
using System.Collections;
using CharacterKit.Combat;
using CharacterKit.UI;
using CharacterKit.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace CharacterKit.Game
{
    public class EncounterController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Health _playerHealth;
        [SerializeField] private Health _bossHealth;

        [Header("Settings")]
        [SerializeField] private InputActionReference _restartAction;
        [SerializeField] private float _victoryDelay = 1.5f;
        [SerializeField] private float _defeatDelay = 1f;


        [Header("UI References")]
        [SerializeField] private EndScreenView _endScreenView;

        public EncounterResult Result { get; private set; } = EncounterResult.Ongoing;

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
        private void HandlePlayerDied() => Finish(EncounterResult.Defeat);
        private void HandleBossDied() => Finish(EncounterResult.Victory);

        private void Finish(EncounterResult result)
        {
            if (Result != EncounterResult.Ongoing) 
                return;

            Result = result;
            _endScreenView.HandleShowScreen(result);

            float duration = Result == EncounterResult.Victory ? _victoryDelay : _defeatDelay;
            StartCoroutine(ShowResult(duration));
        }
        private IEnumerator ShowResult(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);

            if (_restartAction != null)
            {
                _restartAction.action.Enable();
                _restartAction.action.performed += HandleRestart;
            }
        }
        private void HandleRestart(InputAction.CallbackContext context)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}


